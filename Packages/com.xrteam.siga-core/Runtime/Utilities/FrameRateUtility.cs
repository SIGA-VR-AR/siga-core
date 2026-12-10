using System.Threading;
using UnityEngine;

namespace SIGA.Core.Utilities
{
    /// <summary>
    /// Utilitários para acompanhar a estabilidade da taxa de quadros.
    /// </summary>
    public static class FrameRateUtility
    {
        /// <summary>
        /// Aguarda até que a taxa de quadros se mantenha acima de um mínimo por um período contínuo.
        /// </summary>
        /// <remarks>
        /// Um único quadro abaixo do mínimo reinicia a contagem. Usa tempo não escalado.
        /// </remarks>
        /// <param name="minimumFrameRate">Quadros por segundo considerados estáveis.</param>
        /// <param name="stableSeconds">Tempo contínuo, em segundos, acima do mínimo.</param>
        /// <param name="maxWaitSeconds">Tempo máximo de espera, em segundos.</param>
        /// <param name="cancellationToken">Cancela a espera.</param>
        /// <returns><c>true</c> se estabilizou; <c>false</c> se o tempo máximo foi atingido.</returns>
        public static async Awaitable<bool> WaitForStableFrameRateAsync(
            float minimumFrameRate,
            float stableSeconds,
            float maxWaitSeconds,
            CancellationToken cancellationToken = default)
        {
            float elapsed = 0f;
            float stable = 0f;

            while (true)
            {
                await Awaitable.NextFrameAsync(cancellationToken);

                float deltaTime = Mathf.Max(Time.unscaledDeltaTime, 0.0001f);
                elapsed += deltaTime;
                stable = 1f / deltaTime >= minimumFrameRate ? stable + deltaTime : 0f;

                if (stable >= stableSeconds)
                {
                    return true;
                }

                if (elapsed >= maxWaitSeconds)
                {
                    return false;
                }
            }
        }
    }
}
