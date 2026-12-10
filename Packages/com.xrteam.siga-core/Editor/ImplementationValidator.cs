using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace SIGA.Core.Editor
{
    /// <summary>
    /// Verifica, ao abrir o Editor, se o projeto tem exatamente uma implementação do SIGA-Core instalada.
    /// </summary>
    [InitializeOnLoad]
    internal static class ImplementationValidator
    {
        private const string MissingWarningShownKey = "SIGA.Core.Editor.MissingImplementationWarningShown";

        static ImplementationValidator()
        {
            EditorApplication.delayCall += () => Validate(logWhenValid: false);
        }

        [MenuItem("Tools/SIGA Core/Validate Implementation")]
        private static void ValidateFromMenu()
        {
            SessionState.EraseBool(MissingWarningShownKey);
            Validate(logWhenValid: true);
        }

        /// <summary>Lista as implementações carregadas (SDK e assembly).</summary>
        internal static List<(string Sdk, string Assembly)> FindImplementations()
        {
            string coreName = typeof(SIGAImplementationAttribute).Assembly.GetName().Name;
            var result = new List<(string, string)>();

            foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                if (assembly.IsDynamic || !assembly.GetReferencedAssemblies().Any(r => r.Name == coreName))
                {
                    continue;
                }

                var attribute = assembly.GetCustomAttribute<SIGAImplementationAttribute>();
                if (attribute != null)
                {
                    result.Add((attribute.SdkName, assembly.GetName().Name));
                }
            }

            return result;
        }

        private static void Validate(bool logWhenValid)
        {
            List<(string Sdk, string Assembly)> implementations = FindImplementations();

            if (implementations.Count == 0)
            {
                if (!SessionState.GetBool(MissingWarningShownKey, false))
                {
                    SessionState.SetBool(MissingWarningShownKey, true);
                    Debug.LogWarning("[SIGA Core] Nenhuma implementação instalada. Adicione um pacote de implementação " +
                                     "(com.xrteam.siga-core.xri ou com.xrteam.siga-core.meta) pelo Package Manager.");
                }
            }
            else if (implementations.Count > 1)
            {
                string list = string.Join(", ", implementations.Select(i => $"{i.Sdk} ({i.Assembly})"));
                Debug.LogError($"[SIGA Core] Mais de uma implementação instalada: {list}. Cada projeto deve usar " +
                               "apenas um pacote de implementação; remova os demais pelo Package Manager.");
            }
            else if (logWhenValid)
            {
                Debug.Log($"[SIGA Core] Implementação instalada: {implementations[0].Sdk} ({implementations[0].Assembly}).");
            }
        }
    }
}
