using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1
{
     public class NodoCliente
    {
        int codigoCliente;
        string nombre, apellidoPat, apellidoMat;
        DateTime fechaEnvio;
        int pesoEncom, cantEncom, origen, destino;
        NodoCliente direccion;
        public NodoCliente()
        {
            codigoCliente = 0;
            nombre = "";
            apellidoPat = "";
            apellidoMat = "";
            fechaEnvio = default;
            pesoEncom = 0;
            cantEncom = 0;
            origen = 0;
            destino = 0;
            direccion = null;
        }

        public string Nombre { get => nombre; set => nombre = value; }
        public string ApellidoPat { get => apellidoPat; set => apellidoPat = value; }
        public string ApellidoMat { get => apellidoMat; set => apellidoMat = value; }
        public DateTime FechaEnvio { get => fechaEnvio; set => fechaEnvio = value; }
        public int Destino { get => destino; set => destino = value; }
        public int PesoEncom { get => pesoEncom; set => pesoEncom = value; }
        public int CantEncom { get => cantEncom; set => cantEncom = value; }
        public int Origen { get => origen; set => origen = value; }
        public int CodigoCliente { get => codigoCliente; set => codigoCliente = value; }
        
        internal NodoCliente Direccion { get => direccion; set => direccion = value; }
    }
}
