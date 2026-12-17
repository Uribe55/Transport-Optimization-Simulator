using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1.Entidades
{
    internal class E_Asignaciones
    {
        public int codigo_asig { get; set; }
        public int codigo_ejec { get; set; }      // FK → tb_resultados
        public int codigo_dist { get; set; }      // FK → tb_distribuidora
        public int codigo_dest { get; set; }      // FK → tb_destino
        public int cantidad { get; set; }
        public decimal costo_unitario { get; set; }
    }
}
