using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace SIGA.Core.Utilities
{
    /// <summary>
    /// Gera um relatório das câmeras e AudioListeners da cena para diagnosticar problemas comuns em VR.
    /// </summary>
    /// <remarks>
    /// Aponta, sem corrigir: mais de uma câmera desenhando na tela (imagem dupla ou com zoom diferente),
    /// mais de uma câmera com a tag MainCamera (<c>Camera.main</c> ambíguo) e mais de um AudioListener ativo.
    /// Câmeras com RenderTexture são ignoradas na contagem. Em pilhas de câmeras da URP, câmeras overlay
    /// também aparecem como "desenhando na tela"; nesse caso o aviso pode ser esperado.
    /// </remarks>
    public static class CameraDiagnostics
    {
        /// <summary>Monta o relatório das câmeras carregadas.</summary>
        /// <returns>Texto do relatório, pronto para o Console.</returns>
        public static string BuildReport()
        {
            var report = new StringBuilder();
            Camera[] cameras = Object.FindObjectsByType<Camera>(FindObjectsInactive.Include);

            var onScreen = new List<Camera>();
            var mainTagged = new List<Camera>();
            foreach (Camera camera in cameras)
            {
                if (camera.isActiveAndEnabled && camera.targetTexture == null)
                {
                    onScreen.Add(camera);
                }

                if (camera.CompareTag("MainCamera"))
                {
                    mainTagged.Add(camera);
                }
            }

            report.AppendLine("[SIGA Core] Diagnóstico de câmeras");
            report.AppendLine($"Câmeras: {cameras.Length} | desenhando na tela: {onScreen.Count}");
            report.AppendLine($"Camera.main: {(Camera.main != null ? PathOf(Camera.main.transform) : "nenhuma")}");

            foreach (Camera camera in cameras)
            {
                report.AppendLine($"  [{(camera.isActiveAndEnabled ? "ON " : "off")}] {PathOf(camera.transform)} " +
                                  $"fov={camera.fieldOfView:F1} depth={camera.depth} olho={camera.stereoTargetEye} " +
                                  $"rt={(camera.targetTexture != null ? camera.targetTexture.name : "-")} tag={camera.tag}");
            }

            if (onScreen.Count == 0)
            {
                report.AppendLine("AVISO: nenhuma câmera ativa desenhando na tela.");
            }
            else if (onScreen.Count > 1)
            {
                report.AppendLine($"AVISO: {onScreen.Count} câmeras desenham na tela ao mesmo tempo. " +
                                  "Fora de pilhas de câmeras, isso causa imagem dupla em VR.");
            }

            if (mainTagged.Count > 1)
            {
                report.AppendLine($"AVISO: {mainTagged.Count} câmeras com a tag MainCamera; Camera.main fica ambíguo.");
                foreach (Camera camera in mainTagged)
                {
                    report.AppendLine($"  - {PathOf(camera.transform)}");
                }
            }

            int activeListeners = 0;
            foreach (AudioListener listener in Object.FindObjectsByType<AudioListener>())
            {
                if (listener.isActiveAndEnabled)
                {
                    activeListeners++;
                }
            }

            if (activeListeners != 1)
            {
                report.AppendLine($"AVISO: {activeListeners} AudioListeners ativos; o esperado é 1.");
            }

            return report.ToString();
        }

        private static string PathOf(Transform transform)
        {
            var path = new StringBuilder(transform.name);
            while (transform.parent != null)
            {
                transform = transform.parent;
                path.Insert(0, transform.name + "/");
            }

            return path.ToString();
        }
    }
}
