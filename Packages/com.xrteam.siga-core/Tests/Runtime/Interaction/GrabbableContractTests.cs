using NUnit.Framework;
using SIGA.Core.Interaction;

namespace SIGA.Core.Tests
{
    /// <summary>
    /// Testes do contrato <see cref="IGrabbable"/>, executados por cada pacote de implementação.
    /// </summary>
    /// <remarks>
    /// Para usar, herde a classe no assembly de testes da implementação e informe como criar o objeto e como
    /// simular a pegada com o SDK. Os objetos criados devem ser registrados com <see cref="SIGACoreTestFixture.Track{T}"/>
    /// ou <see cref="SIGACoreTestFixture.NewGameObject"/> para serem destruídos ao fim de cada teste.
    /// </remarks>
    public abstract class GrabbableContractTests : SIGACoreTestFixture
    {
        /// <summary>Cria um objeto pronto para ser pego, com a implementação de <see cref="IGrabbable"/>.</summary>
        protected abstract IGrabbable CreateGrabbable();

        /// <summary>Faz uma mão pegar o objeto usando o SDK.</summary>
        protected abstract void Grab(IGrabbable grabbable);

        /// <summary>Faz a mão soltar o objeto usando o SDK.</summary>
        protected abstract void Release(IGrabbable grabbable);

        [Test]
        public void NewGrabbable_IsNotGrabbed()
        {
            Assert.IsFalse(CreateGrabbable().IsGrabbed);
        }

        [Test]
        public void Grab_SetsIsGrabbedAndRaisesGrabbedOnce()
        {
            IGrabbable grabbable = CreateGrabbable();
            int grabbed = 0, released = 0;
            grabbable.Grabbed += () => grabbed++;
            grabbable.Released += () => released++;

            Grab(grabbable);

            Assert.IsTrue(grabbable.IsGrabbed);
            Assert.AreEqual(1, grabbed);
            Assert.AreEqual(0, released);
        }

        [Test]
        public void Release_ClearsIsGrabbedAndRaisesReleasedOnce()
        {
            IGrabbable grabbable = CreateGrabbable();
            Grab(grabbable);
            int grabbed = 0, released = 0;
            grabbable.Grabbed += () => grabbed++;
            grabbable.Released += () => released++;

            Release(grabbable);

            Assert.IsFalse(grabbable.IsGrabbed);
            Assert.AreEqual(0, grabbed);
            Assert.AreEqual(1, released);
        }
    }
}
