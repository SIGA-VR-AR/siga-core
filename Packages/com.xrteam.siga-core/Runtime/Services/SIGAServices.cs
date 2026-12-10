using System;
using System.Collections.Generic;
using UnityEngine;

namespace SIGA.Core.Services
{
    /// <summary>
    /// Registro central dos serviços globais do SIGA-Core (ex.: jogador, hápticos).
    /// </summary>
    /// <remarks>
    /// Os pacotes de implementação registram os serviços; o código do projeto só os consulta pelo contrato:
    /// <code>SIGAServices.Get&lt;IPlayer&gt;().TeleportTo(destino);</code>
    /// Serviços sem dependência de cena são registrados com <c>[RuntimeInitializeOnLoadMethod]</c>;
    /// serviços que dependem de objetos da cena são registrados pelo rig no <c>Awake</c> e removidos no <c>OnDestroy</c>.
    /// </remarks>
    public static class SIGAServices
    {
        private static readonly Dictionary<Type, object> _services = new Dictionary<Type, object>();

        /// <summary>Registra (ou substitui) a implementação do contrato <typeparamref name="T"/>.</summary>
        public static void Register<T>(T service) where T : class
        {
            if (service == null)
            {
                throw new ArgumentNullException(nameof(service));
            }

            _services[typeof(T)] = service;
        }

        /// <summary>
        /// Remove o registro de <typeparamref name="T"/> somente se ele ainda apontar para <paramref name="service"/>.
        /// </summary>
        /// <remarks>
        /// Evita que um rig sendo destruído remova o serviço já registrado pelo rig da cena seguinte.
        /// </remarks>
        /// <returns><c>true</c> se o registro foi removido.</returns>
        public static bool Unregister<T>(T service) where T : class
        {
            if (_services.TryGetValue(typeof(T), out object current) && ReferenceEquals(current, service))
            {
                return _services.Remove(typeof(T));
            }

            return false;
        }

        /// <summary>Obtém a implementação registrada de <typeparamref name="T"/>, se houver.</summary>
        /// <remarks>Componentes destruídos são tratados como não registrados.</remarks>
        public static bool TryGet<T>(out T service) where T : class
        {
            if (_services.TryGetValue(typeof(T), out object current))
            {
                if (current is UnityEngine.Object unityObject && unityObject == null)
                {
                    _services.Remove(typeof(T));
                }
                else
                {
                    service = (T)current;
                    return true;
                }
            }

            service = null;
            return false;
        }

        /// <summary>Obtém a implementação registrada de <typeparamref name="T"/>.</summary>
        /// <exception cref="InvalidOperationException">Nenhuma implementação registrada.</exception>
        public static T Get<T>() where T : class
        {
            if (TryGet(out T service))
            {
                return service;
            }

            throw new InvalidOperationException(
                $"[SIGA Core] Nenhuma implementação registrada para {typeof(T).Name}. Verifique se um pacote de " +
                "implementação do SIGA-Core está instalado e se o rig do pacote está na cena.");
        }

        /// <summary>Indica se há uma implementação registrada de <typeparamref name="T"/>.</summary>
        public static bool IsRegistered<T>() where T : class => TryGet(out T _);

        // Também limpa o registro ao entrar em Play Mode com o recarregamento de domínio desativado.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        internal static void Clear() => _services.Clear();
    }
}
