using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1.Entidades
{
    internal class E_Destino
    {
        public int codigo_dest { get; set; }
        public string nom_dest { get; set; }
        public string ubicacion { get; set; }
        public bool activo { get; set; } = true;
        public int codigo_destino_final { get; set; }   // 4,5,6
    }
}
