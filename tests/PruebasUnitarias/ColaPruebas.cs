using System;
using Metodos_de_Transportes;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace PruebasUnitarias
{
    [TestClass]
    public class ColaPruebas
    {
        [TestMethod]
        public void ColaNueva_EstaVacia()
        {
            var cola = new Cola();

            Assert.IsTrue(cola.Cola_VaciaCliente());
            Assert.IsNull(cola.Dev_FrenteCliente());
            Assert.IsNull(cola.Dev_FinalCliente());
            Assert.IsTrue(cola.Cola_VaciaRungeKutta());
            Assert.IsNull(cola.Dev_FrenteRungeKutta());
            Assert.IsNull(cola.Dev_FinalRungeKutta());
        }

        [TestMethod]
        public void EncolarCliente_ConservaDatosYOrdenFIFO()
        {
            var cola = new Cola();
            var fecha = new DateTime(2025, 11, 1);

            cola.EncolarCliente(1, "Ana", "Ejemplo", "Prueba", 12, 2, fecha, 1, 4);
            cola.EncolarCliente(2, "Luis", "Muestra", "Ficticio", 8, 1, fecha.AddDays(1), 2, 5);

            var primero = cola.Dev_FrenteCliente();
            Assert.AreEqual(1, primero.CodigoCliente);
            Assert.AreEqual("Ana", primero.Nombre);
            Assert.AreEqual("Ejemplo", primero.ApellidoPat);
            Assert.AreEqual("Prueba", primero.ApellidoMat);
            Assert.AreEqual(12, primero.PesoEncom);
            Assert.AreEqual(2, primero.CantEncom);
            Assert.AreEqual(1, primero.Origen);
            Assert.AreEqual(4, primero.Destino);
            Assert.AreEqual(2, cola.Dev_FinalCliente().CodigoCliente);

            var desencolado1 = cola.DesencolarCliente();
            var desencolado2 = cola.DesencolarCliente();
            Assert.AreEqual(1, desencolado1.CodigoCliente);
            Assert.AreEqual(2, desencolado2.CodigoCliente);
            Assert.IsTrue(cola.Cola_VaciaCliente());
        }

        [TestMethod]
        public void EncolarRungeKutta_ConservaOrdenYPermiteModificarPosicion()
        {
            var cola = new Cola();

            cola.EncolarRungeKutta(5);
            cola.EncolarRungeKutta(10);
            cola.EncolarRungeKutta(15);

            cola.ModificarPosicion(1, 99);

            Assert.AreEqual(5, cola.DesencolarRungeKutta().Num);
            Assert.AreEqual(99, cola.DesencolarRungeKutta().Num);
            Assert.AreEqual(15, cola.DesencolarRungeKutta().Num);
            Assert.IsTrue(cola.Cola_VaciaRungeKutta());
        }

        [TestMethod]
        public void Clonar_CopiaSoloLaColaRungeKutta()
        {
            var original = new Cola();
            original.EncolarCliente(1, "Ana", "Ejemplo", "Prueba", 1, 1, DateTime.Today, 1, 4);
            original.EncolarRungeKutta(7);
            original.EncolarRungeKutta(8);

            var clon = original.Clonar();

            Assert.IsTrue(clon.Cola_VaciaCliente());
            Assert.AreEqual(7, clon.Dev_FrenteRungeKutta().Num);
            Assert.AreEqual(8, clon.Dev_FinalRungeKutta().Num);
            Assert.AreEqual(7, clon.DesencolarRungeKutta().Num);
            Assert.AreEqual(8, clon.DesencolarRungeKutta().Num);

            // El original permanece intacto
            Assert.AreEqual(7, original.Dev_FrenteRungeKutta().Num);
            Assert.IsFalse(original.Cola_VaciaCliente());
        }
    }
}
