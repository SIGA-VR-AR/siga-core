using NUnit.Framework;
using Oculus.Interaction;
using SIGA.Core.Meta.Interaction;
using SIGA.Core.Tests;
using UnityEngine;
using IGrabbable = SIGA.Core.Interaction.IGrabbable;

namespace SIGA.Core.Meta.Tests
{
    /// <remarks>
    /// Simula os interactables do Interaction SDK enviando seus <see cref="PointerEvent"/>s ao <see cref="Grabbable"/>.
    /// </remarks>
    public sealed class MetaGrabbableContractTests : GrabbableContractTests
    {
        private const int FirstHand = 1;
        private const int SecondHand = 2;

        protected override IGrabbable CreateGrabbable()
        {
            GameObject item = NewGameObject("Grabbable");
            item.SetActive(false);
            item.AddComponent<BoxCollider>();
            item.AddComponent<Grabbable>();
            var grabbable = item.AddComponent<MetaGrabbable>();
            item.SetActive(true);
            return grabbable;
        }

        protected override void Grab(IGrabbable grabbable) => Grab(grabbable, FirstHand);

        protected override void Release(IGrabbable grabbable) => Release(grabbable, FirstHand);

        [Test]
        public void SecondHand_DoesNotRaiseAgain_ReleasedOnlyWhenLastHandReleases()
        {
            IGrabbable grabbable = CreateGrabbable();
            int grabbed = 0, released = 0;
            grabbable.Grabbed += () => grabbed++;
            grabbable.Released += () => released++;

            Grab(grabbable, FirstHand);
            Grab(grabbable, SecondHand);
            Release(grabbable, FirstHand);

            Assert.IsTrue(grabbable.IsGrabbed);
            Assert.AreEqual(1, grabbed);
            Assert.AreEqual(0, released);

            Release(grabbable, SecondHand);

            Assert.IsFalse(grabbable.IsGrabbed);
            Assert.AreEqual(1, grabbed);
            Assert.AreEqual(1, released);
        }

        private static void Grab(IGrabbable grabbable, int hand)
        {
            Send(grabbable, hand, PointerEventType.Hover);
            Send(grabbable, hand, PointerEventType.Select);
        }

        private static void Release(IGrabbable grabbable, int hand)
        {
            Send(grabbable, hand, PointerEventType.Unselect);
            Send(grabbable, hand, PointerEventType.Unhover);
        }

        private static void Send(IGrabbable grabbable, int hand, PointerEventType type)
        {
            Transform transform = ((Component)grabbable).transform;
            var pose = new Pose(transform.position, transform.rotation);
            ((Component)grabbable).GetComponent<Grabbable>().ProcessPointerEvent(new PointerEvent(hand, type, pose));
        }
    }
}
