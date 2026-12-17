using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1
{
     public class NodoRungeKutta
    {
        int num;
        NodoRungeKutta direccion;
        public NodoRungeKutta()
        {
            num = 0;
            direccion = null;
        }

        public int Num { get => num; set => num = value; }
        internal NodoRungeKutta Direccion { get => direccion; set => direccion = value; }
    }
}
