using SIGA.Core.Interaction;
using SIGA.Core.Tests;
using SIGA.Core.XRI.Interaction;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

namespace SIGA.Core.XRI.Tests
{
    public sealed class XRIGrabbableContractTests : GrabbableContractTests
    {
        private sealed class TestInteractor : XRBaseInteractor
        {
        }

        private XRInteractionManager _manager;
        private TestInteractor _hand;

        protected override IGrabbable CreateGrabbable()
        {
            _manager = NewGameObject("Interaction Manager").AddComponent<XRInteractionManager>();

            GameObject hand = NewGameObject("Hand");
            hand.SetActive(false);
            _hand = hand.AddComponent<TestInteractor>();
            _hand.interactionManager = _manager;
            hand.SetActive(true);

            GameObject item = NewGameObject("Grabbable");
            item.SetActive(false);
            item.AddComponent<BoxCollider>();
            item.AddComponent<XRGrabInteractable>().interactionManager = _manager;
            var grabbable = item.AddComponent<XRIGrabbable>();
            item.SetActive(true);
            return grabbable;
        }

        protected override void Grab(IGrabbable grabbable) =>
            _manager.SelectEnter((IXRSelectInteractor)_hand, InteractableOf(grabbable));

        protected override void Release(IGrabbable grabbable) =>
            _manager.SelectExit((IXRSelectInteractor)_hand, InteractableOf(grabbable));

        private static IXRSelectInteractable InteractableOf(IGrabbable grabbable) =>
            ((Component)grabbable).GetComponent<XRGrabInteractable>();
    }
}
