using System.Threading;
using UnityEngine;
using UnityEngine.Rendering;

namespace SIGA.Core.Scenes
{
    /// <summary>
    /// Aquece uma cena recém-carregada renderizando-a fora da tela em várias direções.
    /// </summary>
    /// <remarks>
    /// Força o envio de malhas e texturas à GPU e a compilação de variantes de shader antes
    /// que o jogador olhe para elas, reduzindo travadas na primeira vez que algo aparece.
    /// </remarks>
    public static class ScenePrewarmer
    {
        private static readonly float[] Pitches = { -20f, 0f, 25f };

        /// <summary>Renderiza a cena fora da tela a partir de <paramref name="center"/>.</summary>
        /// <param name="center">Ponto de observação, normalmente a posição do jogador.</param>
        /// <param name="directions">Quantidade de direções horizontais (360° / N).</param>
        /// <param name="farClip">Distância máxima renderizada, em metros.</param>
        /// <param name="rendersPerFrame">Renderizações por quadro, para espalhar o custo.</param>
        /// <param name="cancellationToken">Cancela o aquecimento.</param>
        public static async Awaitable PrewarmAsync(
            Vector3 center,
            int directions,
            float farClip = 100f,
            int rendersPerFrame = 3,
            CancellationToken cancellationToken = default)
        {
            if (directions <= 0)
            {
                return;
            }

            var go = new GameObject("SIGA Core Prewarm Camera") { hideFlags = HideFlags.HideAndDontSave };
            go.transform.position = center;

            var camera = go.AddComponent<Camera>();
            camera.enabled = false;
            camera.stereoTargetEye = StereoTargetEyeMask.None;
            camera.fieldOfView = 100f;
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = Mathf.Max(1f, farClip);
            camera.clearFlags = CameraClearFlags.SolidColor;

            var target = new RenderTexture(256, 256, 16) { hideFlags = HideFlags.HideAndDontSave };
            camera.targetTexture = target;

            try
            {
                int count = 0;
                int batch = Mathf.Max(1, rendersPerFrame);

                for (int i = 0; i < directions; i++)
                {
                    foreach (float pitch in Pitches)
                    {
                        go.transform.rotation = Quaternion.Euler(pitch, i * (360f / directions), 0f);
                        Render(camera, target);

                        if (++count % batch == 0)
                        {
                            await Awaitable.NextFrameAsync(cancellationToken);
                        }
                    }
                }
            }
            finally
            {
                camera.targetTexture = null;
                target.Release();
                Object.Destroy(target);
                Object.Destroy(go);
            }
        }

        private static void Render(Camera camera, RenderTexture target)
        {
            if (GraphicsSettings.currentRenderPipeline != null)
            {
                var request = new RenderPipeline.StandardRequest { destination = target };
                if (RenderPipeline.SupportsRenderRequest(camera, request))
                {
                    RenderPipeline.SubmitRenderRequest(camera, request);
                    return;
                }
            }

            camera.Render();
        }
    }
}
