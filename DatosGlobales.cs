using Metodos_de_Transportes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1
{
    public static class DatosGlobales
    {
        private static Cola colaOferta_CB,colaOferta_LP, colaOferta_TJ, colaDemanda_SC, colaDemanda_SU, colaDemanda_OR;
        private static Cola colaOferta;
        private static Cola colaDemanda;
        private static Cola colaOfertaAnterior;
        private static Cola colaDemandaAnterior;
        private static Lista matrizCostos;
        internal static Cola ColaOferta { get => colaOferta; set => colaOferta = value; }
        internal static Cola ColaDemanda { get => colaDemanda; set => colaDemanda = value; }
        internal static Lista MatrizCostos { get => matrizCostos; set => matrizCostos = value; }
        internal static Cola ColaOfertaAnterior { get => colaOfertaAnterior; set => colaOfertaAnterior = value; }
        internal static Cola ColaDemandaAnterior { get => colaDemandaAnterior; set => colaDemandaAnterior = value; }
        public static Cola ColaOferta_CB { get => colaOferta_CB; set => colaOferta_CB = value; }
        public static Cola ColaOferta_LP { get => colaOferta_LP; set => colaOferta_LP = value; }
        public static Cola ColaOferta_TJ { get => colaOferta_TJ; set => colaOferta_TJ = value; }
        public static Cola ColaDemanda_SC { get => colaDemanda_SC; set => colaDemanda_SC = value; }
        public static Cola ColaDemanda_SU { get => colaDemanda_SU; set => colaDemanda_SU = value; }
        public static Cola ColaDemanda_OR { get => colaDemanda_OR; set => colaDemanda_OR = value; }
    }
}
