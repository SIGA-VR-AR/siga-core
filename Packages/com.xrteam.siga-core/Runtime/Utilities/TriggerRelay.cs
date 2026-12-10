using System;
using UnityEngine;

namespace SIGA.Core.Utilities
{
    /// <summary>
    /// Repassa os eventos de trigger de um <see cref="Collider"/> para quem se inscrever.
    /// </summary>
    /// <remarks>
    /// O Unity só envia OnTriggerEnter/OnTriggerExit a componentes no mesmo objeto do Collider.
    /// Use este componente quando o Collider estiver em outro objeto.
    /// </remarks>
    [RequireComponent(typeof(Collider))]
    public sealed class TriggerRelay : MonoBehaviour
    {
        /// <summary>Disparado quando um Collider entra no trigger.</summary>
        public event Action<Collider> TriggerEntered;

        /// <summary>Disparado quando um Collider sai do trigger.</summary>
        public event Action<Collider> TriggerExited;

        private void OnTriggerEnter(Collider other) => TriggerEntered?.Invoke(other);

        private void OnTriggerExit(Collider other) => TriggerExited?.Invoke(other);
    }
}
