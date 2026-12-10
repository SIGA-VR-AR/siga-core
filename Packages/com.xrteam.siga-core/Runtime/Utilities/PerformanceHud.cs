using System.Text;
using UnityEngine;

namespace SIGA.Core.Utilities
{
    /// <summary>
    /// Mostra FPS e tempo de quadro na frente do jogador, dentro do headset.
    /// </summary>
    /// <remarks>
    /// Verde = no alvo, amarelo = perto, vermelho = abaixo. Usa <see cref="TextMesh"/>,
    /// sem depender de UI. Destinado a desenvolvimento; remova ou desative em builds finais.
    /// </remarks>
    [DisallowMultipleComponent]
    public sealed class PerformanceHud : MonoBehaviour
    {
        private const float DefaultTargetFrameRate = 72f;
        private const float RefreshInterval = 0.25f;

        [Tooltip("Câmera da cabeça. Vazio = usa Camera.main.")]
        [SerializeField] private Transform head;

        [Tooltip("Posição do texto em relação à cabeça, em metros.")]
        [SerializeField] private Vector3 offset = new Vector3(0f, -0.25f, 1f);

        [Tooltip("FPS alvo para as cores. 0 = usa a taxa do display XR (ou 72).")]
        [Min(0f)]
        [SerializeField] private float targetFrameRate;

        [Tooltip("Suavização da média: 0 = instantânea, 0,95 = bem suave.")]
        [Range(0f, 0.95f)]
        [SerializeField] private float smoothing = 0.8f;

        [Tooltip("Mostra a versão do aplicativo e do SIGA Core.")]
        [SerializeField] private bool showBuildInfo = true;

        [Min(0.0001f)]
        [SerializeField] private float characterSize = 0.004f;

        private readonly StringBuilder _builder = new StringBuilder(96);
        private TextMesh _text;
        private Transform _attachedHead;
        private float _averageDelta = 1f / DefaultTargetFrameRate;
        private float _nextRefresh;

        private void OnEnable()
        {
            if (_text != null)
            {
                _text.gameObject.SetActive(true);
            }
        }

        private void OnDisable()
        {
            if (_text != null)
            {
                _text.gameObject.SetActive(false);
            }
        }

        private void OnDestroy()
        {
            if (_text != null)
            {
                Destroy(_text.gameObject);
            }
        }

        private void Update()
        {
            _averageDelta = Mathf.Lerp(Time.unscaledDeltaTime, _averageDelta, smoothing);

            if (Time.unscaledTime < _nextRefresh || !EnsureText())
            {
                return;
            }

            _nextRefresh = Time.unscaledTime + RefreshInterval;

            float target = ResolveTargetFrameRate();
            float fps = 1f / Mathf.Max(_averageDelta, 0.0001f);

            _builder.Clear();
            _builder.Append(Mathf.RoundToInt(fps)).Append(" fps | ")
                .Append((_averageDelta * 1000f).ToString("F1")).Append(" ms | alvo ")
                .Append(Mathf.RoundToInt(target));

            if (showBuildInfo)
            {
                _builder.Append('\n').Append(Application.productName).Append(" v").Append(Application.version)
                    .Append(" | SIGA Core ").Append(SIGACoreInfo.PackageVersion);
            }

            _text.text = _builder.ToString();
            _text.color = fps >= target * 0.95f ? Color.green
                : fps >= target * 0.75f ? Color.yellow
                : Color.red;
        }

        private float ResolveTargetFrameRate()
        {
            if (targetFrameRate > 0f)
            {
                return targetFrameRate;
            }

            return XRDisplayUtility.TryGetRefreshRate(out float refreshRate) ? refreshRate : DefaultTargetFrameRate;
        }

        private bool EnsureText()
        {
            Transform currentHead = head != null ? head : (Camera.main != null ? Camera.main.transform : null);
            if (currentHead == null)
            {
                return false;
            }

            if (_text == null)
            {
                var go = new GameObject("SIGA Core Performance HUD") { hideFlags = HideFlags.DontSave };
                _text = go.AddComponent<TextMesh>();
                _text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                _text.fontSize = 64;
                _text.anchor = TextAnchor.MiddleCenter;
                _text.alignment = TextAlignment.Center;
                go.GetComponent<MeshRenderer>().sharedMaterial = _text.font.material;
                _attachedHead = null;
            }

            if (_attachedHead != currentHead)
            {
                _text.transform.SetParent(currentHead, false);
                _text.transform.localRotation = Quaternion.identity;
                _attachedHead = currentHead;
            }

            _text.transform.localPosition = offset;
            _text.characterSize = characterSize;
            return true;
        }
    }
}
