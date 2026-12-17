using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1.Entidades
{
    internal class E_Resultado
    {
        public int codigo_ejec { get; set; }
        public string metodo_vogel { get; set; }
        public string metodo_eno { get; set; }
        public bool activo { get; set; } = true;
    }
}
