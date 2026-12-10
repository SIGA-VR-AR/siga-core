using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SIGA.Core.Utilities
{
    /// <summary>
    /// Feedback de acerto e erro: pinta renderers e toca um som.
    /// </summary>
    /// <remarks>
    /// A cor é aplicada por <see cref="MaterialPropertyBlock"/> nas propriedades <c>_BaseColor</c> (URP)
    /// e <c>_Color</c> (Built-in), sem criar cópias de material.
    /// </remarks>
    public sealed class ResultFeedback : MonoBehaviour
    {
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int ColorId = Shader.PropertyToID("_Color");

        [Header("Cor")]
        [Tooltip("Renderers pintados. Vazio = apenas som.")]
        [SerializeField] private Renderer[] targets = new Renderer[0];

        [SerializeField] private Color successColor = new Color(0.2f, 0.8f, 0.3f);
        [SerializeField] private Color failureColor = new Color(0.85f, 0.2f, 0.2f);
        [SerializeField] private Color neutralColor = new Color(0.75f, 0.75f, 0.78f);

        [Tooltip("Segundos até voltar à cor original. 0 = mantém a cor.")]
        [Min(0f)]
        [SerializeField] private float restoreAfter;

        [Header("Som")]
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private AudioClip successClip;
        [SerializeField] private AudioClip failureClip;

        private readonly Dictionary<Renderer, Color[]> _originalColors = new Dictionary<Renderer, Color[]>();
        private MaterialPropertyBlock _block;
        private Coroutine _restoreRoutine;

        private void Reset()
        {
            Renderer own = GetComponent<Renderer>();
            if (own != null)
            {
                targets = new[] { own };
            }

            audioSource = GetComponent<AudioSource>();
        }

        private void OnDisable()
        {
            _restoreRoutine = null;
        }

        /// <summary>Mostra o resultado de uma tentativa.</summary>
        /// <param name="success"><c>true</c> para acerto; <c>false</c> para erro.</param>
        public void Show(bool success)
        {
            if (success)
            {
                ShowSuccess();
            }
            else
            {
                ShowFailure();
            }
        }

        /// <summary>Pinta com a cor de acerto e toca o som de acerto.</summary>
        public void ShowSuccess()
        {
            Paint(successColor);
            Play(successClip);
        }

        /// <summary>Pinta com a cor de erro e toca o som de erro.</summary>
        public void ShowFailure()
        {
            Paint(failureColor);
            Play(failureClip);
        }

        /// <summary>Pinta com a cor neutra, sem som (ex.: nada respondido ainda).</summary>
        public void ShowNeutral()
        {
            Paint(neutralColor);
        }

        /// <summary>Volta os renderers à cor original do material.</summary>
        public void Restore()
        {
            if (_restoreRoutine != null)
            {
                StopCoroutine(_restoreRoutine);
                _restoreRoutine = null;
            }

            _block ??= new MaterialPropertyBlock();
            foreach (KeyValuePair<Renderer, Color[]> entry in _originalColors)
            {
                if (entry.Key == null)
                {
                    continue;
                }

                entry.Key.GetPropertyBlock(_block);
                _block.SetColor(BaseColorId, entry.Value[0]);
                _block.SetColor(ColorId, entry.Value[1]);
                entry.Key.SetPropertyBlock(_block);
            }
        }

        private void Paint(Color color)
        {
            _block ??= new MaterialPropertyBlock();

            foreach (Renderer target in targets)
            {
                if (target == null)
                {
                    continue;
                }

                if (!_originalColors.ContainsKey(target))
                {
                    _originalColors[target] = new[] { ReadColor(target, BaseColorId), ReadColor(target, ColorId) };
                }

                target.GetPropertyBlock(_block);
                _block.SetColor(BaseColorId, color);
                _block.SetColor(ColorId, color);
                target.SetPropertyBlock(_block);
            }

            if (_restoreRoutine != null)
            {
                StopCoroutine(_restoreRoutine);
                _restoreRoutine = null;
            }

            if (restoreAfter > 0f && isActiveAndEnabled)
            {
                _restoreRoutine = StartCoroutine(RestoreLater());
            }
        }

        private void Play(AudioClip clip)
        {
            if (audioSource != null && clip != null)
            {
                audioSource.PlayOneShot(clip);
            }
        }

        private IEnumerator RestoreLater()
        {
            yield return new WaitForSeconds(restoreAfter);
            _restoreRoutine = null;
            Restore();
        }

        private static Color ReadColor(Renderer renderer, int propertyId)
        {
            Material material = renderer.sharedMaterial;
            return material != null && material.HasProperty(propertyId) ? material.GetColor(propertyId) : Color.white;
        }
    }
}
