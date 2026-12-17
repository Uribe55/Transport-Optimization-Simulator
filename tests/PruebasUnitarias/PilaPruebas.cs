using WindowsFormsApp1;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace PruebasUnitarias
{
    [TestClass]
    public class PilaPruebas
    {
        [TestMethod]
        public void PilaNueva_EstaVacia()
        {
            var pila = new Pila();

            Assert.IsTrue(pila.PilaVacia());
            Assert.IsNull(pila.DevolverCima());
        }

        [TestMethod]
        public void ApilarYDesapilar_SigueOrdenLIFO()
        {
            var pila = new Pila();

            pila.Apilar(10);
            pila.Apilar(20);
            pila.Apilar(30);

            Assert.IsFalse(pila.PilaVacia());
            Assert.AreEqual(30, pila.DevolverCima().Numero);

            Assert.AreEqual(30, pila.Desapilar().Numero);
            Assert.AreEqual(20, pila.Desapilar().Numero);
            Assert.AreEqual(10, pila.Desapilar().Numero);
            Assert.IsTrue(pila.PilaVacia());
        }

        [TestMethod]
        public void Desapilar_VaciaDevuelveNull()
        {
            var pila = new Pila();

            Assert.IsNull(pila.Desapilar());
        }
    }
}
