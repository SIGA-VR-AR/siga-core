using System;

namespace SIGA.Core
{
    /// <summary>
    /// Identifica uma assembly como implementação dos contratos do SIGA-Core para um SDK.
    /// </summary>
    /// <remarks>
    /// Cada pacote de implementação (ex.: <c>com.xrteam.siga-core.xri</c>) declara o atributo uma única vez:
    /// <code>[assembly: SIGAImplementation("XRI")]</code>
    /// A validação do Editor usa o atributo para avisar quando nenhuma ou mais de uma implementação está instalada.
    /// </remarks>
    [AttributeUsage(AttributeTargets.Assembly)]
    public sealed class SIGAImplementationAttribute : Attribute
    {
        /// <param name="sdkName">Nome curto do SDK implementado (ex.: "XRI", "Meta").</param>
        public SIGAImplementationAttribute(string sdkName)
        {
            SdkName = sdkName;
        }

        /// <summary>Nome curto do SDK implementado.</summary>
        public string SdkName { get; }
    }
}
