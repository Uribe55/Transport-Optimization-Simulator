using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp1.Datos;
using WindowsFormsApp1.Representacion.Reportes;

namespace WindowsFormsApp1
{
    public partial class UC_ResultadosBD : UserControl
    {
        // 👉 valores que vienen de OTRO formulario
        public string NomOrigen { get; set; }
        public string UbiOrigen { get; set; }
        public string NomDest { get; set; }
        public string UbiDest { get; set; }

        private int codigoEjecucion;
        D_Resultados dResultados = new D_Resultados();
        public UC_ResultadosBD()
        {
            InitializeComponent();
        }
        public UC_ResultadosBD(string nomOrigen, string ubiOrigen,
                            string nomDest, string ubiDest) : this()
        {
            NomOrigen = nomOrigen;
            UbiOrigen = ubiOrigen;
            NomDest = nomDest;
            UbiDest = ubiDest;
        }
        private void Btn_Reporte_Click(object sender, EventArgs e)
        {
            Frmrpt_Cliente oRpt_01 = new Frmrpt_Cliente();

            // No filtramos nada → se muestran TODOS
            oRpt_01.FiltroNomOrigen = null;
            oRpt_01.FiltroUbiOrigen = null;
            oRpt_01.FiltroNomDest = null;
            oRpt_01.FiltroUbiDest = null;
            oRpt_01.FiltroCliente = null;

            oRpt_01.ShowDialog();
        }
    }
}
