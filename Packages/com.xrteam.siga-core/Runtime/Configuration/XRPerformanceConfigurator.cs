using System;
using UnityEngine;
using UnityEngine.XR;
using SIGA.Core.Utilities;

namespace SIGA.Core.Configuration
{
    /// <summary>
    /// Aplica a renderização foveada usando a API XR do Unity, sem depender de SDKs de fabricante.
    /// </summary>
    /// <remarks>
    /// A foveação renderiza a periferia da imagem com menos resolução, com grande economia de GPU.
    /// Os ajustes são aplicados quando o display XR estiver em execução; fora do headset nada acontece.
    /// No Quest com OpenXR, o recurso de foveação também precisa estar habilitado nas configurações do OpenXR.
    /// </remarks>
    [DisallowMultipleComponent]
    public sealed class XRPerformanceConfigurator : MonoBehaviour
    {
        [Tooltip("Intensidade da foveação: 0 = desligada, 1 = máxima.")]
        [Range(0f, 1f)]
        [SerializeField] private float foveationLevel = 0.5f;

        [Tooltip("Permite foveação guiada pelo olhar em headsets com rastreamento ocular. Quest 2 e Quest 3 não têm.")]
        [SerializeField] private bool allowGazeFoveation;

        [Tooltip("Segundos esperando o display XR iniciar antes de desistir.")]
        [Min(0f)]
        [SerializeField] private float timeoutSeconds = 10f;

        /// <summary>Intensidade da foveação, de 0 a 1. Alterar reaplica as configurações.</summary>
        public float FoveationLevel
        {
            get => foveationLevel;
            set
            {
                foveationLevel = Mathf.Clamp01(value);
                TryApply();
            }
        }

        /// <summary>Permite foveação guiada pelo olhar. Alterar reaplica as configurações.</summary>
        public bool AllowGazeFoveation
        {
            get => allowGazeFoveation;
            set
            {
                allowGazeFoveation = value;
                TryApply();
            }
        }

        private async void Start()
        {
            float deadline = Time.realtimeSinceStartup + timeoutSeconds;

            try
            {
                // O display XR pode levar até três quadros para inicializar por completo.
                while (Time.frameCount < 3 || !TryApply())
                {
                    if (Time.realtimeSinceStartup >= deadline)
                    {
                        Debug.Log("[SIGA Core] Nenhum display XR em execução; foveação não aplicada.", this);
                        return;
                    }

                    await Awaitable.NextFrameAsync(destroyCancellationToken);
                }
            }
            catch (OperationCanceledException)
            {
            }
        }

        /// <summary>Aplica as configurações ao display XR em execução.</summary>
        /// <returns><c>true</c> se havia um display XR para receber as configurações.</returns>
        public bool TryApply()
        {
            if (!XRDisplayUtility.TryGetRunningDisplay(out XRDisplaySubsystem display))
            {
                return false;
            }

            display.foveatedRenderingLevel = foveationLevel;
            display.foveatedRenderingFlags = allowGazeFoveation
                ? XRDisplaySubsystem.FoveatedRenderingFlags.GazeAllowed
                : XRDisplaySubsystem.FoveatedRenderingFlags.None;
            return true;
        }
    }
}
