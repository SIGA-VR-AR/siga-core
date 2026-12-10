using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using SIGA.Core.Utilities;

namespace SIGA.Core.Scenes
{
    /// <summary>
    /// Carrega e descarrega cenas de forma assíncrona, com cortina opcional durante a troca.
    /// </summary>
    /// <remarks>
    /// Fluxo do carregamento: cobre a visão, carrega a cena, aquece a cena (opcional),
    /// espera a taxa de quadros estabilizar (opcional) e libera a visão.
    /// Para trocas com <see cref="LoadSceneMode.Single"/>, mantenha este componente e o
    /// <see cref="ScreenFader"/> na mesma hierarquia, com <c>persistAcrossScenes</c> ligado.
    /// </remarks>
    [DisallowMultipleComponent]
    public sealed class SceneLoader : MonoBehaviour
    {
        [Tooltip("Cortina usada durante a troca. Opcional.")]
        [SerializeField] private ScreenFader fader;

        [Tooltip("Modo usado por Load(string).")]
        [SerializeField] private LoadSceneMode defaultMode = LoadSceneMode.Single;

        [Tooltip("Mantém o objeto raiz deste componente entre trocas de cena (DontDestroyOnLoad).")]
        [SerializeField] private bool persistAcrossScenes = true;

        [Tooltip("Ao carregar aditivamente, torna a nova cena a cena ativa.")]
        [SerializeField] private bool setActiveSceneOnAdditive = true;

        [Header("Estabilização")]
        [Tooltip("Mantém a cortina até a taxa de quadros estabilizar.")]
        [SerializeField] private bool waitForStableFrameRate = true;

        [Min(1f)]
        [SerializeField] private float minimumFrameRate = 45f;

        [Min(0f)]
        [SerializeField] private float stableSeconds = 1f;

        [Tooltip("Tempo máximo de espera; depois disso a cortina abre mesmo sem estabilizar.")]
        [Min(0f)]
        [SerializeField] private float maxWaitSeconds = 10f;

        [Header("Aquecimento")]
        [Tooltip("Direções renderizadas fora da tela após o carregamento. 0 = desligado.")]
        [Min(0)]
        [SerializeField] private int prewarmDirections;

        [Min(1f)]
        [SerializeField] private float prewarmFarClip = 100f;

        [Header("Eventos")]
        [SerializeField] private UnityEvent<string> loadStarted = new UnityEvent<string>();
        [SerializeField] private UnityEvent<float> progressChanged = new UnityEvent<float>();
        [SerializeField] private UnityEvent<string> loadCompleted = new UnityEvent<string>();

        /// <summary>Indica se há um carregamento ou descarregamento em andamento.</summary>
        public bool IsBusy { get; private set; }

        /// <summary>Disparado no início do carregamento, com o nome da cena.</summary>
        public UnityEvent<string> LoadStarted => loadStarted;

        /// <summary>Progresso do carregamento, de 0 a 1.</summary>
        public UnityEvent<float> ProgressChanged => progressChanged;

        /// <summary>Disparado quando a cena foi carregada e a visão liberada.</summary>
        public UnityEvent<string> LoadCompleted => loadCompleted;

        private void Awake()
        {
            if (persistAcrossScenes)
            {
                DontDestroyOnLoad(transform.root.gameObject);
            }
        }

        /// <summary>Carrega a cena no modo padrão. Para uso em UnityEvents.</summary>
        /// <param name="sceneName">Nome ou caminho da cena na Build Profile.</param>
        public void Load(string sceneName) => RunAndForget(LoadAsync(sceneName, defaultMode));

        /// <summary>Carrega a cena aditivamente. Para uso em UnityEvents.</summary>
        /// <param name="sceneName">Nome ou caminho da cena na Build Profile.</param>
        public void LoadAdditive(string sceneName) => RunAndForget(LoadAsync(sceneName, LoadSceneMode.Additive));

        /// <summary>Descarrega uma cena aditiva. Para uso em UnityEvents.</summary>
        /// <param name="sceneName">Nome ou caminho da cena.</param>
        public void Unload(string sceneName) => RunAndForget(UnloadAsync(sceneName));

        /// <summary>Carrega uma cena de forma assíncrona.</summary>
        /// <param name="sceneName">Nome ou caminho da cena na Build Profile.</param>
        /// <param name="mode">Substituir as cenas abertas ou adicionar à atual.</param>
        public async Awaitable LoadAsync(string sceneName, LoadSceneMode mode)
        {
            if (!CanStart(sceneName))
            {
                return;
            }

            if (!Application.CanStreamedLevelBeLoaded(sceneName))
            {
                Debug.LogError($"[SIGA Core] A cena '{sceneName}' não está na Build Profile.", this);
                return;
            }

            IsBusy = true;
            ScreenFader activeFader = fader;

            try
            {
                loadStarted.Invoke(sceneName);
                progressChanged.Invoke(0f);

                if (activeFader != null)
                {
                    await activeFader.FadeOutAsync();
                }

                AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName, mode);
                if (operation == null)
                {
                    Debug.LogError($"[SIGA Core] Não foi possível carregar a cena '{sceneName}'.", this);
                    return;
                }

                // Segura a ativação até a leitura terminar para evitar uma travada no meio do carregamento.
                operation.allowSceneActivation = false;
                while (operation.progress < 0.9f)
                {
                    progressChanged.Invoke(operation.progress / 0.9f * 0.9f);
                    await Awaitable.NextFrameAsync();
                }

                operation.allowSceneActivation = true;
                await operation;

                if (this == null)
                {
                    return;
                }

                if (mode == LoadSceneMode.Additive && setActiveSceneOnAdditive)
                {
                    Scene loaded = FindScene(sceneName);
                    if (loaded.IsValid())
                    {
                        SceneManager.SetActiveScene(loaded);
                    }
                }

                if (prewarmDirections > 0)
                {
                    await ScenePrewarmer.PrewarmAsync(GetPrewarmCenter(), prewarmDirections, prewarmFarClip,
                        cancellationToken: destroyCancellationToken);
                }

                progressChanged.Invoke(1f);

                if (waitForStableFrameRate)
                {
                    bool stable = await FrameRateUtility.WaitForStableFrameRateAsync(
                        minimumFrameRate, stableSeconds, maxWaitSeconds, destroyCancellationToken);

                    if (!stable)
                    {
                        Debug.LogWarning($"[SIGA Core] '{sceneName}' carregada, mas a taxa de quadros não estabilizou " +
                                         $"acima de {minimumFrameRate:0} FPS em {maxWaitSeconds:0.#} s.", this);
                    }
                }
            }
            finally
            {
                if (activeFader != null)
                {
                    await activeFader.FadeInAsync();
                }

                IsBusy = false;
            }

            if (this != null)
            {
                loadCompleted.Invoke(sceneName);
            }
        }

        /// <summary>Descarrega uma cena aditiva de forma assíncrona.</summary>
        /// <param name="sceneName">Nome ou caminho da cena.</param>
        public async Awaitable UnloadAsync(string sceneName)
        {
            if (!CanStart(sceneName))
            {
                return;
            }

            Scene scene = FindScene(sceneName);
            if (!scene.IsValid() || !scene.isLoaded)
            {
                Debug.LogWarning($"[SIGA Core] A cena '{sceneName}' não está carregada.", this);
                return;
            }

            IsBusy = true;
            try
            {
                AsyncOperation operation = SceneManager.UnloadSceneAsync(scene);
                if (operation != null)
                {
                    await operation;
                }
            }
            finally
            {
                IsBusy = false;
            }
        }

        private bool CanStart(string sceneName)
        {
            if (string.IsNullOrEmpty(sceneName))
            {
                Debug.LogError("[SIGA Core] Nome de cena vazio.", this);
                return false;
            }

            if (IsBusy)
            {
                Debug.LogWarning($"[SIGA Core] Já existe uma troca de cena em andamento; '{sceneName}' foi ignorada.", this);
                return false;
            }

            return true;
        }

        private Vector3 GetPrewarmCenter()
        {
            Camera main = Camera.main;
            return main != null ? main.transform.position : transform.position;
        }

        private static Scene FindScene(string sceneName)
        {
            return sceneName.Contains("/")
                ? SceneManager.GetSceneByPath(sceneName.EndsWith(".unity") ? sceneName : sceneName + ".unity")
                : SceneManager.GetSceneByName(sceneName);
        }

        private static async void RunAndForget(Awaitable awaitable)
        {
            try
            {
                await awaitable;
            }
            catch (OperationCanceledException)
            {
            }
        }
    }
}
