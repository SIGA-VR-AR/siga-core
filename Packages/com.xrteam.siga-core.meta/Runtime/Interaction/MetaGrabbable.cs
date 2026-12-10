using System;
using Oculus.Interaction;
using UnityEngine;
using IGrabbable = SIGA.Core.Interaction.IGrabbable;

namespace SIGA.Core.Meta.Interaction
{
    /// <summary>
    /// Implementação de <see cref="IGrabbable"/> sobre o <see cref="Grabbable"/> do Meta XR Interaction SDK.
    /// </summary>
    /// <remarks>
    /// Adicione ao objeto que já tem (ou receberá) um <see cref="Grabbable"/>. Os interactables de grab do SDK
    /// encaminham seus eventos ao <see cref="Grabbable"/> configurado como Pointable Element. O código do projeto
    /// usa apenas o contrato: <c>GetComponent&lt;IGrabbable&gt;()</c>.
    /// </remarks>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Grabbable))]
    public sealed class MetaGrabbable : MonoBehaviour, IGrabbable
    {
        private Grabbable _grabbable;
        private bool _wasGrabbed;

        /// <inheritdoc />
        public event Action Grabbed;

        /// <inheritdoc />
        public event Action Released;

        /// <inheritdoc />
        public bool IsGrabbed => Pointable.SelectingPoints != null && Pointable.SelectingPointsCount > 0;

        private Grabbable Pointable =>
            _grabbable != null ? _grabbable : _grabbable = GetComponent<Grabbable>();

        private void OnEnable()
        {
            _wasGrabbed = IsGrabbed;
            Pointable.WhenPointerEventRaised += OnPointerEventRaised;
        }

        private void OnDisable()
        {
            if (_grabbable == null)
            {
                return;
            }

            _grabbable.WhenPointerEventRaised -= OnPointerEventRaised;
        }

        private void OnPointerEventRaised(PointerEvent _)
        {
            bool isGrabbed = IsGrabbed;
            if (isGrabbed == _wasGrabbed)
            {
                return;
            }

            _wasGrabbed = isGrabbed;
            if (isGrabbed)
            {
                Grabbed?.Invoke();
            }
            else
            {
                Released?.Invoke();
            }
        }
    }
}
