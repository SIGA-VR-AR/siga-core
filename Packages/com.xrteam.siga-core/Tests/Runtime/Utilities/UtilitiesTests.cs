using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using SIGA.Core.Utilities;

namespace SIGA.Core.Tests
{
    public sealed class UtilitiesTests : SIGACoreTestFixture
    {
        [Test]
        public void ResultFeedback_TintsAndRestoresOriginalColor()
        {
            GameObject cube = Track(GameObject.CreatePrimitive(PrimitiveType.Cube));
            var renderer = cube.GetComponent<Renderer>();
            var feedback = cube.AddComponent<ResultFeedback>();
            SetPrivateField(feedback, "targets", new[] { renderer });
            Color original = renderer.sharedMaterial.HasProperty("_BaseColor")
                ? renderer.sharedMaterial.GetColor("_BaseColor")
                : Color.white;

            var block = new MaterialPropertyBlock();
            feedback.ShowFailure();
            renderer.GetPropertyBlock(block);
            AssertColor(new Color(0.85f, 0.2f, 0.2f), block.GetColor("_BaseColor"));

            feedback.Restore();
            renderer.GetPropertyBlock(block);
            AssertColor(original, block.GetColor("_BaseColor"));
        }

        [UnityTest]
        public IEnumerator PerformanceHud_ShowsFrameRateAndVersionNearHead()
        {
            Camera cam = NewMainCamera(Vector3.zero);
            NewGameObject("Hud").AddComponent<PerformanceHud>();
            yield return new WaitForSeconds(0.4f);

            Transform hud = cam.transform.Find("SIGA Core Performance HUD");
            Assert.IsNotNull(hud);
            string text = hud.GetComponent<TextMesh>().text;
            StringAssert.Contains("fps", text);
            StringAssert.Contains("SIGA Core " + SIGACoreInfo.PackageVersion, text);
        }

        [Test]
        public void CameraDiagnostics_ReportsDuplicateMainCameras()
        {
            NewMainCamera(Vector3.zero);
            NewMainCamera(Vector3.one);

            StringAssert.Contains("com a tag MainCamera", CameraDiagnostics.BuildReport());
        }

        private static void AssertColor(Color expected, Color actual)
        {
            Assert.That(((Vector4)(expected - actual)).magnitude, Is.LessThan(1e-3f), $"esperado {expected}, obtido {actual}");
        }
    }
}
