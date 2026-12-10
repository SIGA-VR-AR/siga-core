using UnityEditor;
using UnityEngine;
using SIGA.Core.Utilities;

namespace SIGA.Core.Editor
{
    internal static class CameraDiagnosticsMenu
    {
        [MenuItem("Tools/SIGA Core/Diagnose Cameras")]
        private static void Run()
        {
            Debug.Log(CameraDiagnostics.BuildReport());
        }
    }
}
