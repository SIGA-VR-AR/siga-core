using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;
using SIGA.Core.Configuration;

namespace SIGA.Core.Tests
{
    public sealed class ConfigurationTests : SIGACoreTestFixture
    {
        [UnityTest]
        public IEnumerator XRPerformanceConfigurator_DoesNothingWithoutXRDisplay()
        {
            var configurator = NewGameObject("Performance").AddComponent<XRPerformanceConfigurator>();
            yield return null;
            yield return null;

            Assert.IsFalse(configurator.TryApply());
        }
    }
}
