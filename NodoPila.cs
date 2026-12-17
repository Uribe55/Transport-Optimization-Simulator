using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1
{
    public class NodoPila
    {
        int numero;
        NodoPila direccion;

        public NodoPila()
        {
            numero = 0;
            direccion = null;
        }

        public int Numero { get => numero; set => numero = value; }
        public NodoPila Direccion { get => direccion; set => direccion = value; }
    }
}
