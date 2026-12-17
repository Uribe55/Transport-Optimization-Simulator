using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1
{
    class NodoOfertante
    {
        int codigoOfertante, oferta;
        string nombre, ubicacion;
        NodoOfertante direccion;
        bool activo;
        public NodoOfertante()
        {
            codigoOfertante = 0;
            oferta = 0;
            nombre = "";
            ubicacion = "";
            direccion = null;
            activo = false;
        }
        public int CodigoOfertante { get => codigoOfertante; set => codigoOfertante = value; }
        public int Oferta { get => oferta; set => oferta = value; }
        public string Nombre { get => nombre; set => nombre = value; }
        public string Ubicacion { get => ubicacion; set => ubicacion = value; }
        public bool Activo { get => activo; set => activo = value; }
        internal NodoOfertante Direccion { get => direccion; set => direccion = value; }
    }
}
