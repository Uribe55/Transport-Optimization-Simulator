using Microsoft.Reporting.WinForms;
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

namespace WindowsFormsApp1.Representacion.Reportes
{
    public partial class Frmrpt_Cliente : Form
    {
        // 🔹 PROPIEDADES PÚBLICAS QUE USAMOS COMO FILTROS
        public string FiltroCliente { get; set; }
        public string FiltroNomOrigen { get; set; }
        public string FiltroUbiOrigen { get; set; }
        public string FiltroNomDest { get; set; }
        public string FiltroUbiDest { get; set; }

        private readonly D_Reportes dReportes = new D_Reportes();
        public Frmrpt_Cliente()
        {
            InitializeComponent();
            this.Load += Frmrpt_Cliente_Load;
        }
        private void CargarReporte()
        {
            try
            {
                // 🔹 Si alguna cadena viene vacía o null, NO filtra por ese campo
                string texto = string.IsNullOrWhiteSpace(FiltroCliente) ? null : FiltroCliente;
                string nomOri = string.IsNullOrWhiteSpace(FiltroNomOrigen) ? null : FiltroNomOrigen;
                string ubiOri = string.IsNullOrWhiteSpace(FiltroUbiOrigen) ? null : FiltroUbiOrigen;
                string nomDest = string.IsNullOrWhiteSpace(FiltroNomDest) ? null : FiltroNomDest;
                string ubiDest = string.IsNullOrWhiteSpace(FiltroUbiDest) ? null : FiltroUbiDest;

                // 🔹 Traer TODOS los registros que cumplan los filtros
                DataTable tabla = dReportes.ListarReporte(
                    texto,
                    nomOri,
                    ubiOri,
                    nomDest,
                    ubiDest);

                // 🔹 Configurar el ReportViewer
                reportViewer1.Reset();
                reportViewer1.ProcessingMode = ProcessingMode.Local;
                reportViewer1.LocalReport.DataSources.Clear();

                // ⚠️ El nombre "DataSet1" debe ser EXACTAMENTE el mismo que en el RDLC
                var rds = new ReportDataSource("DataSet1", tabla);
                reportViewer1.LocalReport.DataSources.Add(rds);

                // ⚠️ Ruta embebida del RDLC (ajústala si tu namespace cambia)
                reportViewer1.LocalReport.ReportEmbeddedResource =
                    "WindowsFormsApp1.Representacion.Reportes.Rpt_Cliente.rdlc";

                reportViewer1.RefreshReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar el reporte:\n" + ex.Message);
            }
        }
        private void Frmrpt_Cliente_Load(object sender, EventArgs e)
        {
            CargarReporte();
        }
    }
}
