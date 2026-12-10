using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using SIGA.Core.Scenes;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace SIGA.Core.Tests
{
    /// <summary>
    /// Inclui a cena de teste do pacote na lista de build apenas durante a execução dos testes.
    /// </summary>
    public sealed class TestSceneBuildSetup : IPrebuildSetup, IPostBuildCleanup
    {
        public const string SceneName = "SIGACoreTestScene";
        public const string ScenePath = "Packages/com.xrteam.siga-core/Tests/Runtime/Scenes/" + SceneName + ".unity";

        public void Setup()
        {
#if UNITY_EDITOR
            var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            if (!scenes.Exists(s => s.path == ScenePath))
            {
                scenes.Add(new EditorBuildSettingsScene(ScenePath, true));
                EditorBuildSettings.scenes = scenes.ToArray();
            }
#endif
        }

        public void Cleanup()
        {
#if UNITY_EDITOR
            var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            if (scenes.RemoveAll(s => s.path == ScenePath) > 0)
            {
                EditorBuildSettings.scenes = scenes.ToArray();
            }
#endif
        }
    }

    public sealed class ScenesTests : SIGACoreTestFixture
    {
        private const string SphereName = "SIGA Core Screen Fade";

        [UnityTest]
        public IEnumerator ScreenFader_CoversAndUncoversAndFollowsNewCamera()
        {
            Camera cam = NewMainCamera(Vector3.zero);
            var fader = NewGameObject("Fader").AddComponent<ScreenFader>();
            fader.DefaultDuration = 0.1f;

            fader.SetOpacity(1f);
            yield return null;
            Transform sphere = cam.transform.Find(SphereName);
            Assert.IsNotNull(sphere, "Esfera não foi presa à câmera");
            var renderer = sphere.GetComponent<Renderer>();
            Assert.IsTrue(renderer.enabled);
            Assert.AreEqual(ScreenFader.ShaderName, renderer.sharedMaterial.shader.name);
            Assert.IsNull(sphere.GetComponent<Collider>());

            fader.FadeIn();
            yield return new WaitForSeconds(0.4f);
            Assert.AreEqual(0f, fader.Opacity);
            Assert.IsFalse(fader.IsFading);
            Assert.IsFalse(renderer.enabled);

            Object.Destroy(cam.gameObject);
            yield return null;
            Camera second = NewMainCamera(Vector3.one);
            fader.SetOpacity(1f);
            yield return null;
            Assert.IsNotNull(second.transform.Find(SphereName), "Esfera não foi recriada na nova câmera");
        }

        [UnityTest]
        [PrebuildSetup(typeof(TestSceneBuildSetup))]
        [PostBuildCleanup(typeof(TestSceneBuildSetup))]
        public IEnumerator SceneLoader_LoadsAdditiveSceneBehindFaderAndUnloads()
        {
            NewMainCamera(Vector3.zero);
            GameObject go = NewGameObject("Loader");
            var fader = go.AddComponent<ScreenFader>();
            fader.DefaultDuration = 0.05f;
            var loader = go.AddComponent<SceneLoader>();
            SetPrivateField(loader, "fader", fader);
            SetPrivateField(loader, "stableSeconds", 0.2f);

            var events = new List<string>();
            float maxProgress = 0f;
            loader.LoadStarted.AddListener(s => events.Add("start:" + s));
            loader.LoadCompleted.AddListener(s => events.Add("done:" + s));
            loader.ProgressChanged.AddListener(p => maxProgress = Mathf.Max(maxProgress, p));

            bool sawCovered = false;
            loader.LoadAdditive(TestSceneBuildSetup.SceneName);
            float timeout = Time.realtimeSinceStartup + 20f;
            while (loader.IsBusy && Time.realtimeSinceStartup < timeout)
            {
                sawCovered |= fader.Opacity >= 1f;
                yield return null;
            }

            Assert.IsFalse(loader.IsBusy, "Carregamento não terminou");
            Assert.IsTrue(sawCovered, "A cortina não cobriu a visão durante a troca");
            CollectionAssert.AreEqual(
                new[] { "start:" + TestSceneBuildSetup.SceneName, "done:" + TestSceneBuildSetup.SceneName }, events);
            Assert.AreEqual(1f, maxProgress);
            Assert.AreEqual(0f, fader.Opacity);

            Scene scene = SceneManager.GetSceneByName(TestSceneBuildSetup.SceneName);
            Assert.IsTrue(scene.isLoaded);
            Assert.AreEqual(scene, SceneManager.GetActiveScene());

            loader.Unload(TestSceneBuildSetup.SceneName);
            timeout = Time.realtimeSinceStartup + 10f;
            while (loader.IsBusy && Time.realtimeSinceStartup < timeout)
            {
                yield return null;
            }

            Assert.IsFalse(SceneManager.GetSceneByName(TestSceneBuildSetup.SceneName).isLoaded);

            LogAssert.Expect(LogType.Error, new Regex("não está na Build Profile"));
            loader.LoadAdditive("CenaQueNaoExiste");
            yield return null;
            Assert.IsFalse(loader.IsBusy);
        }

        [UnityTest]
        public IEnumerator ScenePrewarmer_RendersAndCleansUp()
        {
            Track(GameObject.CreatePrimitive(PrimitiveType.Cube)).transform.position = new Vector3(0f, 0f, 3f);
            Awaitable prewarm = ScenePrewarmer.PrewarmAsync(Vector3.zero, 2, 50f, 2);
            float timeout = Time.realtimeSinceStartup + 10f;
            while (!prewarm.IsCompleted && Time.realtimeSinceStartup < timeout)
            {
                yield return null;
            }

            Assert.IsTrue(prewarm.IsCompleted);
            yield return null;

            foreach (Camera c in Resources.FindObjectsOfTypeAll<Camera>())
            {
                Assert.AreNotEqual("SIGA Core Prewarm Camera", c.name, "Câmera de aquecimento não foi destruída");
            }
        }

#if UNITY_EDITOR
        [Test]
        public void ScreenFadeShader_CompilesAndIsDefaultReference()
        {
            Shader shader = Shader.Find(ScreenFader.ShaderName);
            Assert.IsNotNull(shader);
            Assert.IsFalse(ShaderUtil.ShaderHasError(shader), "Shader com erro de compilação");
            Assert.IsTrue(shader.isSupported);

            var importer = (MonoImporter)AssetImporter.GetAtPath("Packages/com.xrteam.siga-core/Runtime/Scenes/ScreenFader.cs");
            Assert.AreEqual(shader, importer.GetDefaultReference("fadeShader"));
        }
#endif
    }
}
