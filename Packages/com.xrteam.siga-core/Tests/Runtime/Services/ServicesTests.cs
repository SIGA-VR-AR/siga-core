using System;
using NUnit.Framework;
using SIGA.Core.Services;
using UnityEngine;

namespace SIGA.Core.Tests
{
    public sealed class ServicesTests : SIGACoreTestFixture
    {
        private interface IFakeService
        {
        }

        private sealed class FakeService : IFakeService
        {
        }

        private sealed class FakeComponentService : MonoBehaviour, IFakeService
        {
        }

        [SetUp]
        public void ClearRegistry() => SIGAServices.Clear();

        [TearDown]
        public void ClearRegistryAfter() => SIGAServices.Clear();

        [Test]
        public void Get_ReturnsRegisteredImplementation()
        {
            var service = new FakeService();
            SIGAServices.Register<IFakeService>(service);

            Assert.AreSame(service, SIGAServices.Get<IFakeService>());
        }

        [Test]
        public void Get_WithoutRegistration_ThrowsNamingTheContract()
        {
            var exception = Assert.Throws<InvalidOperationException>(() => SIGAServices.Get<IFakeService>());
            StringAssert.Contains(nameof(IFakeService), exception.Message);
        }

        [Test]
        public void Unregister_OnlyRemovesTheSameInstance()
        {
            var previous = new FakeService();
            var current = new FakeService();
            SIGAServices.Register<IFakeService>(previous);
            SIGAServices.Register<IFakeService>(current);

            Assert.IsFalse(SIGAServices.Unregister<IFakeService>(previous));
            Assert.AreSame(current, SIGAServices.Get<IFakeService>());

            Assert.IsTrue(SIGAServices.Unregister<IFakeService>(current));
            Assert.IsFalse(SIGAServices.IsRegistered<IFakeService>());
        }

        [Test]
        public void TryGet_DestroyedComponent_IsTreatedAsNotRegistered()
        {
            GameObject go = NewGameObject("Service");
            SIGAServices.Register<IFakeService>(go.AddComponent<FakeComponentService>());

            UnityEngine.Object.DestroyImmediate(go);

            Assert.IsFalse(SIGAServices.TryGet(out IFakeService service));
            Assert.IsNull(service);
        }
    }
}
