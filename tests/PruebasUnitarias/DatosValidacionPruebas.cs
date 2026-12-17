using System;
using System.Reflection;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace PruebasUnitarias
{
    [TestClass]
    public class DatosValidacionPruebas
    {
        private static bool InvocarValidacion(string metodo, int id)
        {
            var tipo = Assembly.Load("WindowsFormsApp1")
                .GetType("WindowsFormsApp1.Datos.D_Cliente", throwOnError: true);
            var info = tipo.GetMethod(metodo, BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public);
            Assert.IsNotNull(info, "No se encontro el metodo " + metodo);
            return (bool)info.Invoke(null, new object[] { id });
        }

        [TestMethod]
        public void ValidarOrigen_AceptaSoloCodigosFijos1A3()
        {
            Assert.IsTrue(InvocarValidacion("ValidarOrigen", 1));
            Assert.IsTrue(InvocarValidacion("ValidarOrigen", 2));
            Assert.IsTrue(InvocarValidacion("ValidarOrigen", 3));
            Assert.IsFalse(InvocarValidacion("ValidarOrigen", 0));
            Assert.IsFalse(InvocarValidacion("ValidarOrigen", 4));
            Assert.IsFalse(InvocarValidacion("ValidarOrigen", 6));
            Assert.IsFalse(InvocarValidacion("ValidarOrigen", -1));
        }

        [TestMethod]
        public void ValidarDestino_AceptaSoloCodigosFijos4A6()
        {
            Assert.IsTrue(InvocarValidacion("ValidarDestino", 4));
            Assert.IsTrue(InvocarValidacion("ValidarDestino", 5));
            Assert.IsTrue(InvocarValidacion("ValidarDestino", 6));
            Assert.IsFalse(InvocarValidacion("ValidarDestino", 0));
            Assert.IsFalse(InvocarValidacion("ValidarDestino", 1));
            Assert.IsFalse(InvocarValidacion("ValidarDestino", 3));
            Assert.IsFalse(InvocarValidacion("ValidarDestino", 7));
        }
    }
}
