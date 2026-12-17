using System;
using System.Collections.Generic;
using System.Reflection;
using Metodos_de_Transportes;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace PruebasUnitarias
{
    /// <summary>
    /// Pruebas de caracterización del integrador Runge-Kutta 4 usado para
    /// proyectar oferta y demanda. La clase Runge_Kutta es interna en el ensamblado
    /// de la aplicación, por lo que se invoca mediante reflexión sin modificar
    /// el código de producción.
    /// </summary>
    [TestClass]
    public class RungeKuttaPruebas
    {
        private static Tuple<Cola, Cola> EjecutarRK4(
            double a, double b, double y0D, double y0O, int N,
            double alpha, double beta, double gamma, double delta)
        {
            var ensamblado = typeof(Metodos_de_Transportes.Cola).Assembly;
            var tipo = ensamblado.GetType("WindowsFormsApp1.Runge_Kutta", throwOnError: true);
            var instancia = Activator.CreateInstance(tipo);
            var metodo = tipo.GetMethod("RK4", BindingFlags.Instance | BindingFlags.Public);
            var resultado = metodo.Invoke(instancia, new object[] { a, b, y0D, y0O, N, alpha, beta, gamma, delta });
            // El método retorna (Cola, Cola): Item1 = oferta, Item2 = demanda.
            // ValueTuple expone Item1/Item2 como campos públicos.
            var item1 = (Cola)resultado.GetType().GetField("Item1").GetValue(resultado);
            var item2 = (Cola)resultado.GetType().GetField("Item2").GetValue(resultado);
            return Tuple.Create(item1, item2);
        }

        private static List<int> DesencolarTodos(Cola cola)
        {
            var valores = new List<int>();
            while (!cola.Cola_VaciaRungeKutta())
            {
                valores.Add(cola.DesencolarRungeKutta().Num);
            }
            return valores;
        }

        [TestMethod]
        public void RK4_ValoresConstantes_SeMantienenEnCadaPaso()
        {
            // Sin términos de crecimiento ni decrecimiento:
            // O' = 0 y D' = 0 -> valores constantes y0O y y0D.
            var resultado = EjecutarRK4(0, 4, 10, 20, 4, 0, 0, 0, 0);

            var oferta = DesencolarTodos(resultado.Item1);
            var demanda = DesencolarTodos(resultado.Item2);

            CollectionAssert.AreEqual(new[] { 20, 20, 20, 20 }, oferta);
            CollectionAssert.AreEqual(new[] { 10, 10, 10, 10 }, demanda);
        }

        [TestMethod]
        public void RK4_IntegraFuncionLineal_OfertaCreciente()
        {
            // O' = t (alpha = 0, beta = 1), O(0) = 0, N = 2 en [0, 2] con h = 1.
            // Valores exactos: O(1) = 0.5 -> redondeado 0; O(2) = 2 -> 2.
            // D' = 0, D(0) = 0 -> [0, 0].
            var resultado = EjecutarRK4(0, 2, 0, 0, 2, 0, 1, 0, 0);

            CollectionAssert.AreEqual(new[] { 0, 2 }, DesencolarTodos(resultado.Item1));
            CollectionAssert.AreEqual(new[] { 0, 0 }, DesencolarTodos(resultado.Item2));
        }

        [TestMethod]
        public void RK4_IntegraFuncionLineal_DemandaCreciente()
        {
            // D' = t (gamma = 1, delta = 0), D(0) = 0, N = 2 en [0, 2] con h = 1.
            // Valores exactos: D(1) = 0.5 -> redondeado 0; D(2) = 2 -> 2.
            // O' = 0, O(0) = 0 -> [0, 0].
            var resultado = EjecutarRK4(0, 2, 0, 0, 2, 0, 0, 1, 0);

            CollectionAssert.AreEqual(new[] { 0, 0 }, DesencolarTodos(resultado.Item1));
            CollectionAssert.AreEqual(new[] { 0, 2 }, DesencolarTodos(resultado.Item2));
        }
    }
}
