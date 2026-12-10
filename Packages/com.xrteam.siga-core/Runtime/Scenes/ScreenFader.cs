using System;
using System.Threading;
using UnityEngine;
using UnityEngine.Rendering;

namespace SIGA.Core.Scenes
{
    /// <summary>
    /// Cobre a visão do jogador com uma cor sólida, usando uma esfera presa à cabeça.
    /// </summary>
    /// <remarks>
    /// A esfera é desenhada por cima de qualquer geometria (ZTest Always), por isso nenhuma
    /// borda aparece mesmo com objetos próximos ao rosto. Funciona no Built-in e na URP.
    /// Adicione o componente pelo Editor: assim o shader fica referenciado e é incluído na build.
    /// </remarks>
    [DisallowMultipleComponent]
    public sealed class ScreenFader : MonoBehaviour
    {
        /// <summary>Nome do shader usado pela esfera.</summary>
        public const string ShaderName = "Hidden/SIGA Core/Screen Fade";

        private static readonly int ColorId = Shader.PropertyToID("_Color");

        [Tooltip("Câmera da cabeça do jogador. Vazio = usa Camera.main.")]
        [SerializeField] private Transform head;

        [SerializeField] private Color color = Color.black;

        [Tooltip("Duração padrão, em segundos, de FadeOut e FadeIn.")]
        [Min(0f)]
        [SerializeField] private float defaultDuration = 0.5f;

        [Tooltip("Diâmetro da esfera em metros. Deve ser maior que o near clip da câmera.")]
        [Min(0.05f)]
        [SerializeField] private float diameter = 0.7f;

        [Tooltip("Começa com a visão coberta (útil na abertura do aplicativo).")]
        [SerializeField] private bool startOpaque;

        [SerializeField] private Shader fadeShader;

        private Transform _sphere;
        private Renderer _renderer;
        private Material _material;
        private Transform _attachedHead;
        private float _opacity;
        private int _fadeVersion;
        private bool _shaderMissingLogged;

        /// <summary>Opacidade atual da cortina, de 0 (livre) a 1 (coberta).</summary>
        public float Opacity => _opacity;

        /// <summary>Indica se há uma transição em andamento.</summary>
        public bool IsFading { get; private set; }

        /// <summary>Câmera da cabeça. Quando nula, <c>Camera.main</c> é usada.</summary>
        public Transform Head
        {
            get => head;
            set => head = value;
        }

        /// <summary>Cor da cortina. O alfa é controlado pela opacidade.</summary>
        public Color Color
        {
            get => color;
            set
            {
                color = value;
                ApplyOpacity(_opacity);
            }
        }

        /// <summary>Duração padrão, em segundos, das transições.</summary>
        public float DefaultDuration
        {
            get => defaultDuration;
            set => defaultDuration = Mathf.Max(0f, value);
        }

        private void Awake()
        {
            ApplyOpacity(startOpaque ? 1f : 0f);
        }

        private void OnEnable()
        {
            ApplyOpacity(_opacity);
        }

        private void OnDisable()
        {
            if (_renderer != null)
            {
                _renderer.enabled = false;
            }
        }

        private void LateUpdate()
        {
            // Reaplica para recriar a esfera quando a câmera troca (ex.: troca de cena).
            if (_opacity > 0f)
            {
                ApplyOpacity(_opacity);
            }
        }

        private void OnDestroy()
        {
            if (_sphere != null)
            {
                Destroy(_sphere.gameObject);
            }

            if (_material != null)
            {
                Destroy(_material);
            }
        }

        /// <summary>Cobre a visão usando a duração padrão. Para uso em UnityEvents.</summary>
        public void FadeOut() => RunAndForget(FadeOutAsync());

        /// <summary>Libera a visão usando a duração padrão. Para uso em UnityEvents.</summary>
        public void FadeIn() => RunAndForget(FadeInAsync());

        /// <summary>Cobre a visão usando a duração padrão.</summary>
        public Awaitable FadeOutAsync(CancellationToken cancellationToken = default) =>
            FadeToAsync(1f, defaultDuration, cancellationToken);

        /// <summary>Libera a visão usando a duração padrão.</summary>
        public Awaitable FadeInAsync(CancellationToken cancellationToken = default) =>
            FadeToAsync(0f, defaultDuration, cancellationToken);

        /// <summary>
        /// Anima a opacidade até <paramref name="targetOpacity"/>.
        /// Uma nova transição interrompe a anterior.
        /// </summary>
        /// <param name="targetOpacity">Opacidade final, de 0 a 1.</param>
        /// <param name="duration">Duração em segundos, sem influência de <c>Time.timeScale</c>.</param>
        /// <param name="cancellationToken">Cancela a transição.</param>
        public async Awaitable FadeToAsync(float targetOpacity, float duration, CancellationToken cancellationToken = default)
        {
            int version = ++_fadeVersion;
            float start = _opacity;
            float target = Mathf.Clamp01(targetOpacity);
            IsFading = true;

            try
            {
                if (duration <= 0f)
                {
                    ApplyOpacity(target);
                    return;
                }

                float progress = 0f;
                while (progress < 1f)
                {
                    await Awaitable.NextFrameAsync(destroyCancellationToken);
                    cancellationToken.ThrowIfCancellationRequested();

                    if (version != _fadeVersion)
                    {
                        return;
                    }

                    progress += Time.unscaledDeltaTime / duration;
                    ApplyOpacity(Mathf.Lerp(start, target, Mathf.Clamp01(progress)));
                }
            }
            finally
            {
                if (version == _fadeVersion)
                {
                    IsFading = false;
                }
            }
        }

        /// <summary>Define a opacidade imediatamente, interrompendo qualquer transição.</summary>
        /// <param name="opacity">Opacidade de 0 (livre) a 1 (coberta).</param>
        public void SetOpacity(float opacity)
        {
            _fadeVersion++;
            IsFading = false;
            ApplyOpacity(Mathf.Clamp01(opacity));
        }

        private void ApplyOpacity(float opacity)
        {
            _opacity = opacity;

            if (opacity > 0f && isActiveAndEnabled)
            {
                EnsureSphere();
            }

            if (_material != null)
            {
                Color c = color;
                c.a = opacity;
                _material.SetColor(ColorId, c);
            }

            if (_renderer != null)
            {
                _renderer.enabled = opacity > 0f && isActiveAndEnabled;
            }
        }

        private void EnsureSphere()
        {
            Transform currentHead = ResolveHead();
            if (currentHead == null)
            {
                return;
            }

            if (_material == null && !CreateMaterial())
            {
                return;
            }

            if (_sphere == null)
            {
                CreateSphere();
            }

            if (_attachedHead != currentHead)
            {
                _sphere.SetParent(currentHead, false);
                _sphere.localPosition = Vector3.zero;
                _sphere.localRotation = Quaternion.identity;
                _attachedHead = currentHead;
            }

            _sphere.localScale = Vector3.one * diameter;
        }

        private Transform ResolveHead()
        {
            if (head != null && head.gameObject.activeInHierarchy)
            {
                return head;
            }

            Camera main = Camera.main;
            return main != null ? main.transform : null;
        }

        private bool CreateMaterial()
        {
            Shader shader = fadeShader != null ? fadeShader : Shader.Find(ShaderName);
            if (shader == null)
            {
                if (!_shaderMissingLogged)
                {
                    _shaderMissingLogged = true;
                    Debug.LogError($"[SIGA Core] Shader '{ShaderName}' não encontrado. Adicione o {nameof(ScreenFader)} pelo Editor " +
                                   "ou inclua o shader em Project Settings > Graphics > Always Included Shaders.", this);
                }

                return false;
            }

            _material = new Material(shader)
            {
                name = "SIGA Core Screen Fade (Instance)",
                hideFlags = HideFlags.DontSave
            };
            return true;
        }

        private void CreateSphere()
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = "SIGA Core Screen Fade";
            go.hideFlags = HideFlags.DontSave;
            Destroy(go.GetComponent<Collider>());

            _renderer = go.GetComponent<Renderer>();
            _renderer.sharedMaterial = _material;
            _renderer.shadowCastingMode = ShadowCastingMode.Off;
            _renderer.receiveShadows = false;
            _renderer.lightProbeUsage = LightProbeUsage.Off;
            _renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;

            _sphere = go.transform;
            _attachedHead = null;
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
