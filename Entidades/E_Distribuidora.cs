using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1.Entidades
{
    internal class E_Distribuidora
    {
        public int codigo_dist { get; set; }
        public string nom_dist { get; set; }
        public string ubicacion { get; set; }
        public int codigo_origen { get; set; }
        public bool activo { get; set; } = true;
    }
}
