using Metodos_de_Transportes;
using ScottPlot.WinForms;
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
    public partial class UC_Graficas : UserControl
    {
        public UC_Graficas()
        {
            InitializeComponent();
        }

        private void Cbo_Ofertantes_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (Cbo_Ofertantes.SelectedItem.ToString())
            {
                case "Cochabamba":
                    GraficarCola(Fpl_Ofertantes, DatosGlobales.ColaOferta_CB);
                    break;

                case "La Paz":
                    GraficarCola(Fpl_Ofertantes, DatosGlobales.ColaOferta_LP);
                    break;

                case "Tarija":
                    GraficarCola(Fpl_Ofertantes, DatosGlobales.ColaOferta_TJ);
                    break;
            }
        }

        private void Cbo_Demandantes_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (Cbo_Demandantes.SelectedItem.ToString())
            {
                case "Santa Cruz":
                    GraficarCola(Fpl_Demandantes, DatosGlobales.ColaDemanda_SC);
                    break;

                case "Sucre":
                    GraficarCola(Fpl_Demandantes, DatosGlobales.ColaDemanda_SU);
                    break;

                case "Oruro":
                    GraficarCola(Fpl_Demandantes, DatosGlobales.ColaDemanda_OR);
                    break;
            }
        }

        public static (double[] xs, double[] ys) ColaToPlotArraysNoList(Cola cola)
        {
            if (cola == null || cola.Dev_FrenteRungeKutta() == null)
                return (new double[0], new double[0]);
            int cont = 0;
            NodoRungeKutta auxCount = cola.Dev_FrenteRungeKutta();
            while (auxCount != null)
            {
                cont++;
                auxCount = auxCount.Direccion;
            }

            double[] xs = new double[cont];
            double[] ys = new double[cont];

            NodoRungeKutta nodo = cola.Dev_FrenteRungeKutta();
            int i = 0;

            while (nodo != null)
            {
                xs[i] = i;         // iteración
                ys[i] = nodo.Num;  // valor
                nodo = nodo.Direccion;
                i++;
            }

            return (xs, ys);
        }
        private void GraficarCola(ScottPlot.WinForms.FormsPlot plot, Cola cola)
        {
            var (xs, ys) = ColaToPlotArraysNoList(cola);

            plot.Plot.Clear();

            if (xs.Length > 0)
            {
                var sp = plot.Plot.Add.Scatter(xs, ys);
                sp.MarkerSize = 6;
                sp.LineWidth = 2;
            }

            plot.Plot.Axes.AutoScale();
            plot.Refresh();
        }
        private void UC_Graficas_Load(object sender, EventArgs e)
        {

        }
    }
}
