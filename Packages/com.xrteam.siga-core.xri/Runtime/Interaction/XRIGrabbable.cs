using System;
using SIGA.Core.Interaction;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace SIGA.Core.XRI.Interaction
{
    /// <summary>
    /// Implementação de <see cref="IGrabbable"/> sobre o <see cref="XRGrabInteractable"/> do XR Interaction Toolkit.
    /// </summary>
    /// <remarks>
    /// Adicione ao objeto que já tem (ou receberá) um <see cref="XRGrabInteractable"/>. O código do projeto usa
    /// apenas o contrato: <c>GetComponent&lt;IGrabbable&gt;()</c>.
    /// </remarks>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(XRGrabInteractable))]
    public sealed class XRIGrabbable : MonoBehaviour, IGrabbable
    {
        private XRGrabInteractable _interactable;

        /// <inheritdoc />
        public event Action Grabbed;

        /// <inheritdoc />
        public event Action Released;

        /// <inheritdoc />
        public bool IsGrabbed => Interactable.isSelected;

        private XRGrabInteractable Interactable =>
            _interactable != null ? _interactable : _interactable = GetComponent<XRGrabInteractable>();

        private void OnEnable()
        {
            Interactable.firstSelectEntered.AddListener(OnFirstSelectEntered);
            Interactable.lastSelectExited.AddListener(OnLastSelectExited);
        }

        private void OnDisable()
        {
            if (_interactable == null)
            {
                return;
            }

            _interactable.firstSelectEntered.RemoveListener(OnFirstSelectEntered);
            _interactable.lastSelectExited.RemoveListener(OnLastSelectExited);
        }

        private void OnFirstSelectEntered(SelectEnterEventArgs args) => Grabbed?.Invoke();

        private void OnLastSelectExited(SelectExitEventArgs args) => Released?.Invoke();
    }
}
