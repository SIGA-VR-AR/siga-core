using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using SIGA.Core.Player;

namespace SIGA.Core.Tests
{
    public sealed class PlayerTests : SIGACoreTestFixture
    {
        [Test]
        public void ComputeRigPose_PlacesHeadOverTargetAndAlignsForward()
        {
            var rigPosition = new Vector3(2f, 0f, 3f);
            Quaternion rigRotation = Quaternion.Euler(0f, 30f, 0f);
            Vector3 headPosition = rigPosition + new Vector3(0.4f, 1.6f, -0.3f);
            Vector3 headForward = Quaternion.Euler(10f, 50f, 0f) * Vector3.forward;
            var target = new Vector3(-5f, 1f, 8f);

            PlayerTeleporter.ComputeRigPose(rigPosition, rigRotation, headPosition, headForward, target, Vector3.right,
                out Vector3 position, out Quaternion rotation);

            Quaternion delta = rotation * Quaternion.Inverse(rigRotation);
            Vector3 newHead = position + delta * (headPosition - rigPosition);
            Assert.That(newHead.x, Is.EqualTo(-5f).Within(1e-4f));
            Assert.That(newHead.z, Is.EqualTo(8f).Within(1e-4f));
            Assert.That(position.y, Is.EqualTo(1f).Within(1e-4f));
            Assert.That(Vector3.Angle(Flatten(delta * headForward), Vector3.right), Is.LessThan(0.01f));
        }

        [Test]
        public void ComputeRigPose_WithoutForwardKeepsRotation()
        {
            Quaternion rigRotation = Quaternion.Euler(0f, 75f, 0f);
            PlayerTeleporter.ComputeRigPose(Vector3.zero, rigRotation, new Vector3(1f, 1.7f, 0f), Vector3.forward,
                new Vector3(3f, 0f, 3f), null, out Vector3 position, out Quaternion rotation);

            Assert.That(Quaternion.Angle(rotation, rigRotation), Is.LessThan(0.01f));
            Assert.That(Vector3.Distance(position, new Vector3(2f, 0f, 3f)), Is.LessThan(1e-4f));
        }

        [UnityTest]
        public IEnumerator PlayerTeleporter_MovesHeadToTargetAndRestoresCharacterController()
        {
            GameObject rig = NewGameObject("Rig");
            var characterController = rig.AddComponent<CharacterController>();
            Camera cam = NewMainCamera(Vector3.zero);
            cam.transform.SetParent(rig.transform);
            cam.transform.localPosition = new Vector3(0.5f, 1.6f, 0.3f);
            var teleporter = rig.AddComponent<PlayerTeleporter>();
            int count = 0;
            teleporter.Teleported.AddListener(() => count++);
            GameObject target = NewGameObject("Target");
            target.transform.SetPositionAndRotation(new Vector3(10f, 2f, -4f), Quaternion.Euler(0f, 90f, 0f));
            yield return null;

            teleporter.TeleportTo(target.transform);
            yield return new WaitForFixedUpdate();

            Vector3 head = cam.transform.position;
            Assert.That(head.x, Is.EqualTo(10f).Within(1e-3f));
            Assert.That(head.z, Is.EqualTo(-4f).Within(1e-3f));
            Assert.That(rig.transform.position.y, Is.EqualTo(2f).Within(1e-3f));
            Assert.That(Vector3.Angle(Flatten(cam.transform.forward), Vector3.right), Is.LessThan(0.1f));
            Assert.IsTrue(characterController.enabled);
            Assert.AreEqual(1, count);
        }

        [UnityTest]
        public IEnumerator InactivityMonitor_FiresWhenIdleAndRecoversOnMovement()
        {
            Camera cam = NewMainCamera(Vector3.zero);
            var monitor = NewGameObject("Monitor").AddComponent<InactivityMonitor>();
            monitor.InactivitySeconds = 0.2f;
            int inactive = 0, active = 0;
            monitor.BecameInactive.AddListener(() => inactive++);
            monitor.BecameActive.AddListener(() => active++);

            yield return new WaitForSeconds(0.35f);
            Assert.AreEqual(1, inactive);
            Assert.IsTrue(monitor.IsInactive);

            cam.transform.position = new Vector3(1f, 0f, 0f);
            yield return null;
            yield return null;
            Assert.AreEqual(1, active);
            Assert.IsFalse(monitor.IsInactive);

            GameObject watched = NewGameObject("Watched");
            monitor.SetWatchedObjects(new[] { watched.transform });
            yield return new WaitForSeconds(0.35f);
            Assert.AreEqual(2, inactive);

            watched.transform.position += Vector3.up;
            yield return null;
            yield return null;
            Assert.AreEqual(2, active);
        }
    }
}
