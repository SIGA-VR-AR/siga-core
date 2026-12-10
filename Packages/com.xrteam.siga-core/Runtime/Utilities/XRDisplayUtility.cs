using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

namespace SIGA.Core.Utilities
{
    /// <summary>
    /// Acesso ao subsistema de display XR ativo, sem depender de SDKs específicos.
    /// </summary>
    public static class XRDisplayUtility
    {
        private static readonly List<XRDisplaySubsystem> Displays = new List<XRDisplaySubsystem>();

        /// <summary>Obtém o primeiro subsistema de display XR em execução.</summary>
        /// <param name="display">Subsistema encontrado, ou <c>null</c>.</param>
        /// <returns><c>true</c> se há um display XR em execução.</returns>
        public static bool TryGetRunningDisplay(out XRDisplaySubsystem display)
        {
            Displays.Clear();
            SubsystemManager.GetSubsystems(Displays);

            foreach (XRDisplaySubsystem candidate in Displays)
            {
                if (candidate != null && candidate.running)
                {
                    display = candidate;
                    return true;
                }
            }

            display = null;
            return false;
        }

        /// <summary>Obtém a taxa de atualização informada pelo display XR em execução.</summary>
        /// <param name="refreshRate">Taxa em Hz, ou 0 se indisponível.</param>
        /// <returns><c>true</c> se a taxa foi obtida.</returns>
        public static bool TryGetRefreshRate(out float refreshRate)
        {
            refreshRate = 0f;
            return TryGetRunningDisplay(out XRDisplaySubsystem display)
                   && display.TryGetDisplayRefreshRate(out refreshRate)
                   && refreshRate > 0f;
        }
    }
}
