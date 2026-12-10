using System;

namespace SIGA.Core
{
    /// <summary>
    /// Fornece informações de identificação do pacote SIGA Core.
    /// </summary>
    public static class SIGACoreInfo
    {
        /// <summary>
        /// Nome técnico do pacote, conforme definido no <c>package.json</c>.
        /// </summary>
        public const string PackageName = "com.xrteam.siga-core";

        /// <summary>
        /// Nome de exibição do pacote no Package Manager.
        /// </summary>
        public const string DisplayName = "SIGA Core";

        /// <summary>
        /// Versão do pacote no formato SemVer (MAJOR.MINOR.PATCH).
        /// </summary>
        /// <remarks>
        /// Deve ser mantida em sincronia com o campo <c>version</c> do <c>package.json</c>.
        /// </remarks>
        public const string PackageVersion = "1.0.0";

        /// <summary>
        /// Versão atual do Core, útil para comparações em tempo de execução.
        /// </summary>
        public static Version CurrentVersion { get; } = new Version(PackageVersion);
    }
}
