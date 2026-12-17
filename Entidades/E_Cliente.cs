using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1.Entidades
{
    internal class E_Cliente
    {
        public int codigo_clie { get; set; }
        public string nombre_clie { get; set; }
        public string apat_clie { get; set; }
        public string amat_clie { get; set; }
        public DateTime fecha_clie { get; set; }
        public decimal peso { get; set; }
        public int cantidad { get; set; }

        public int codigo_origen { get; set; }      // 1..3
        public int codigo_destino { get; set; }     // 4..6
        public bool activo { get; set; } = true;
    }
}
