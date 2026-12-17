using System;
using System.Reflection;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace PruebasUnitarias
{
    /// <summary>
    /// Pruebas funcionales de los metodos de transporte (balanceo, Vogel y
    /// Esquina Noroeste). La clase Lista es interna y esta acoplada a controles
    /// MaterialSkin solo en los metodos de navegacion, por lo que los metodos de
    /// calculo se invocan mediante reflexion sin modificar el codigo de produccion.
    /// </summary>
    [TestClass]
    public class ListaTransportePruebas
    {
        private static readonly int[,] CostosBase =
        {
            { 2, 3, 1 },
            { 5, 4, 8 },
            { 5, 6, 8 }
        };

        private static object CrearLista(int[] oferta, int[] demanda)
        {
            var ensamblado = typeof(Metodos_de_Transportes.Cola).Assembly;
            var tipo = ensamblado.GetType("WindowsFormsApp1.Lista", throwOnError: true);
            var lista = Activator.CreateInstance(tipo, nonPublic: true);
            tipo.GetMethod("Inicializar").Invoke(lista, null);
            var insertar = tipo.GetMethod("Insertar");

            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                    insertar.Invoke(lista, new object[] { i, j, CostosBase[i, j] });
                insertar.Invoke(lista, new object[] { i, 3, oferta[i] });
            }
            for (int j = 0; j < 3; j++)
                insertar.Invoke(lista, new object[] { 3, j, demanda[j] });

            return lista;
        }

        private static object Invocar(object lista, string metodo, params object[] args)
        {
            var tipo = lista.GetType();
            return tipo.GetMethod(metodo).Invoke(lista, args);
        }

        private static Tuple<int, int> Diferencia(object lista)
        {
            var resultado = Invocar(lista, "DiferenciaBalanceo");
            var tipo = resultado.GetType();
            return Tuple.Create(
                (int)tipo.GetField("Item1").GetValue(resultado),
                (int)tipo.GetField("Item2").GetValue(resultado));
        }

        [TestMethod]
        public void Balanceado_VogelYEsquinaNoroeste_CoincidenConCostosEsperados()
        {
            var lista = CrearLista(new[] { 10, 20, 30 }, new[] { 20, 15, 25 });

            Assert.IsTrue((bool)Invocar(lista, "EstaBalanceado"));
            Assert.AreEqual(290, (int)Invocar(lista, "MetodoVogel", 3, 3, 1));

            Invocar(lista, "ReiniciarEstados", 3, 3, 1);
            Assert.AreEqual(340, (int)Invocar(lista, "MetodoEsquinaNoroeste", 3, 3));
        }

        [TestMethod]
        public void ExcesoOferta_AgregaColumnaFicticiaYCobraCostoCero()
        {
            var lista = CrearLista(new[] { 10, 20, 30 }, new[] { 20, 15, 15 });

            Assert.IsFalse((bool)Invocar(lista, "EstaBalanceado"));
            var diferencia = Diferencia(lista);
            Assert.AreEqual(10, diferencia.Item1);
            Assert.AreEqual(2, diferencia.Item2);

            Invocar(lista, "ConstruirDesbalanceoOfertas", 10);
            Assert.AreEqual(210, (int)Invocar(lista, "MetodoVogel", 3, 3, 2));

            Invocar(lista, "ReiniciarEstados", 3, 4, 2);
            Assert.AreEqual(260, (int)Invocar(lista, "MetodoEsquinaNoroeste_Ofertas", 3, 3));
        }

        [TestMethod]
        public void ExcesoDemanda_AgregaFilaFicticiaYVogelConsideraTodasLasFilas()
        {
            var lista = CrearLista(new[] { 10, 20, 30 }, new[] { 20, 25, 25 });

            Assert.IsFalse((bool)Invocar(lista, "EstaBalanceado"));
            var diferencia = Diferencia(lista);
            Assert.AreEqual(10, diferencia.Item1);
            Assert.AreEqual(3, diferencia.Item2);

            Invocar(lista, "ConstruirDesbalanceoDemanda", 10);
            // La fila ficticia (oferta adicional con costo 0) debe participar en
            // la seleccion de la columna con mayor penalizacion.
            Assert.AreEqual(290, (int)Invocar(lista, "MetodoVogel", 3, 3, 3));

            Invocar(lista, "ReiniciarEstados", 4, 3, 3);
            Assert.AreEqual(320, (int)Invocar(lista, "MetodoEsquinaNoroeste_Demanda", 3, 3));
        }

        [TestMethod]
        public void ExcesoDemanda_AsignacionesRespetanOfertaYDemanda()
        {
            var lista = CrearLista(new[] { 10, 20, 30 }, new[] { 20, 25, 25 });
            Invocar(lista, "ConstruirDesbalanceoDemanda", 10);
            Invocar(lista, "MetodoVogel", 3, 3, 3);

            var tipo = lista.GetType();
            var campo = tipo.GetField("nodosDemanda", BindingFlags.Instance | BindingFlags.NonPublic);
            var matriz = (Array)campo.GetValue(lista);

            int[] oferta = { 10, 20, 30, 10 };
            for (int i = 0; i < 4; i++)
            {
                int suma = 0;
                for (int j = 0; j < 3; j++)
                {
                    var nodo = matriz.GetValue(i, j);
                    suma += (int)nodo.GetType().GetProperty("Asignado").GetValue(nodo);
                }
                int restante = (int)matriz.GetValue(i, 3).GetType().GetProperty("Numero").GetValue(matriz.GetValue(i, 3));
                Assert.AreEqual(0, restante, "La oferta de la fila " + i + " quedo sin asignar");
                Assert.AreEqual(oferta[i], suma, "La oferta de la fila " + i + " no coincide con lo asignado");
            }

            int[] demanda = { 20, 25, 25 };
            for (int j = 0; j < 3; j++)
            {
                int suma = 0;
                for (int i = 0; i < 4; i++)
                {
                    var nodo = matriz.GetValue(i, j);
                    suma += (int)nodo.GetType().GetProperty("Asignado").GetValue(nodo);
                }
                var nodoDemanda = matriz.GetValue(4, j);
                int restante = (int)nodoDemanda.GetType().GetProperty("Numero").GetValue(nodoDemanda);
                Assert.AreEqual(0, restante, "La demanda de la columna " + j + " quedo sin asignar");
                Assert.AreEqual(demanda[j], suma, "La demanda de la columna " + j + " no coincide con lo asignado");
            }
        }
    }
}
