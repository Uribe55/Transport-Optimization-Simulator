using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class UC_OfertaDemanda : UserControl
    {
        public UC_OfertaDemanda()
        {
            InitializeComponent();
        }

        private void UC_OfertaDemanda_Load(object sender, EventArgs e)
        {

        }

        private void Btn_RegistrarOferta_Click(object sender, EventArgs e)
        {
            Txt_NombreSucursalOf.Clear();
        }

        private void Btn_RegistrarDemanda_Click(object sender, EventArgs e)
        {
            Txt_NombreSucursalDem.Clear();
        }

        private void txtUbicacionDem_Click(object sender, EventArgs e)
        {

        }
    }
}
