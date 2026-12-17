using Metodos_de_Transportes;
using ScottPlot;
using ScottPlot.Colormaps;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ScottPlot.WinForms;
namespace WindowsFormsApp1
{
    public partial class UC_MatrizXij : UserControl
    {
        int indice;
        // Parámetros fijos de OFERTA
        double alpha_CB, beta_CB, alpha_LP, beta_LP, alpha_TJ, beta_TJ, gamma_SC, delta_SC, gamma_SU, delta_SU,
        gamma_OR, delta_OR, O0_CB, O0_LP, O0_TJ, D0_SC, D0_SU, D0_OR;
        public UC_MatrizXij()
        {
            InitializeComponent();
            inicializarLsvOfertantes();
            InicializarLsvODemandantes();
            // Parámetros fijos de OFERTA
            alpha_CB = 0.15; beta_CB = 0.25;  // Cochabamba
            alpha_LP = 0.11; beta_LP = 0.18;  // La Paz
            alpha_TJ = 0.124; beta_TJ = 0.22;  // Tarija
            // Parámetros fijos de DEMANDA
            gamma_SC = 0.06; delta_SC = 0.092; // Santa Cruz
            gamma_SU = 0.07; delta_SU = 0.20; // Sucre
            gamma_OR = 0.09; delta_OR = 0.17; // Oruro
            // Valores iniciales de oferta
            O0_CB = 50;
            O0_LP = 60;
            O0_TJ = 30;
            // Valores iniciales de demanda
            D0_SC = 100;
            D0_SU = 50;
            D0_OR = 30;
            indice = 0;
            Swth_Editar.Enabled = false;
            Btn_Comparar.Enabled = false;
        }
        private void inicializarLsvOfertantes()
        {
            Lsv_MatrizOfertantes.Columns.Add("", 60);
            Lsv_MatrizOfertantes.Columns.Add("", 45);
            Lsv_MatrizOfertantes.Columns.Add("", 60);
            Lsv_MatrizOfertantes.Columns.Add("", 45);
            Lsv_MatrizOfertantes.Columns.Add("", 60);
            Lsv_MatrizOfertantes.Columns.Add("", 45);
            Lsv_MatrizOfertantes.Columns.Add("aij", 60);

            for (int i = 1; i <= 3; i++)
            {
                ListViewItem item = new ListViewItem("X" + i + "1");

                for (int j = 2; j <= 6; j++)
                {
                    switch (j)
                    {
                        case 2:
                            item.SubItems.Add(" + ");
                            break;
                        case 3:
                            item.SubItems.Add("X" + i + (j - 1));
                            break;
                        case 4:
                            item.SubItems.Add(" + ");
                            break;
                        case 5:
                            item.SubItems.Add("X" + i + (j - 2));
                            break;
                        case 6:
                            item.SubItems.Add(" = ");
                            break;
                    }
                }

                Lsv_MatrizOfertantes.Items.Add(item);
            }
        }
        private void MostrarResultadosGenerados(Cola cola, ListView lista)
        {
            lista.Items.Clear();
            NodoRungeKutta aux = cola.Dev_FrenteRungeKutta();
            int i = 1;

            while (aux != null)
            {
                ListViewItem item = new ListViewItem("X" + i + "1");
                item.SubItems.Add(" + ");
                item.SubItems.Add("X" + i + "2");
                item.SubItems.Add(" + ");
                item.SubItems.Add("X" + i + "3");
                item.SubItems.Add(" = ");
                item.SubItems.Add(aux.Num.ToString());

                lista.Items.Add(item);

                aux = aux.Direccion;
                i++;
            }
        }
        private void InicializarLsvODemandantes()
        {
            Lsv_MatrizDemandantes.Columns.Add("", 60);
            Lsv_MatrizDemandantes.Columns.Add("", 45);
            Lsv_MatrizDemandantes.Columns.Add("", 60);
            Lsv_MatrizDemandantes.Columns.Add("", 45);
            Lsv_MatrizDemandantes.Columns.Add("", 60);
            Lsv_MatrizDemandantes.Columns.Add("", 45);
            Lsv_MatrizDemandantes.Columns.Add("bij", 60);

            for (int i = 1; i <= 3; i++)
            {
                ListViewItem item = new ListViewItem("X1" + i);
                item.SubItems.Add(" + ");
                item.SubItems.Add("X2" + i);
                item.SubItems.Add(" + ");
                item.SubItems.Add("X3" + i);
                item.SubItems.Add(" = ");

                Lsv_MatrizDemandantes.Items.Add(item);
            }
        }
        private void Swth_Editar_CheckedChanged(object sender, EventArgs e)
        {
            if (indice == 0)
            {
                MessageBox.Show("Primero debe generar los datos.");
                Swth_Editar.Checked = false;
                return;
            }
            bool habilitar = Swth_Editar.Checked;
            Txt_Alpha.Enabled = habilitar;
            Txt_Beta.Enabled = habilitar;
            Txt_Delta.Enabled = habilitar;
            Txt_Gamma.Enabled = habilitar;
            Txt_Oferta.Enabled = habilitar;
            Txt_TiempoOferta.Enabled = habilitar;
            Txt_TiempoDemanda.Enabled = habilitar;
            Txt_Demanda.Enabled = habilitar;
            Btn_Comparar.Enabled = habilitar;
            Cbo_Ofertantes.Enabled = habilitar;
            Cbo_Demandantes.Enabled = habilitar;
        }

        private void Cbo_Demandantes_SelectedIndexChanged(object sender, EventArgs e)
        { }
        private void Txt_Demanda_Click(object sender, EventArgs e)
        { }
        private void Txt_TiempoDemanda_Click(object sender, EventArgs e)
        { }
        private void Txt_TiempoOferta_Click(object sender, EventArgs e)
        { }
        private void Txt_Oferta_Click(object sender, EventArgs e)
        { }
        private void Txt_Delta_Click(object sender, EventArgs e)
        { }
        private void Txt_Gamma_Click(object sender, EventArgs e)
        { }
        private void Txt_Beta_Click(object sender, EventArgs e)
        { }
        private void Txt_Alpha_Click(object sender, EventArgs e)
        { }
        private void Cbo_Ofertantes_SelectedIndexChanged(object sender, EventArgs e)
        { }
        private void UC_MatrizXij_Load(object sender, EventArgs e)
        { }

        private void Btn_Comparar_Click(object sender, EventArgs e)
        {
            try
            {
                if (indice <= 1)
                {
                    throw new Exception("Debe generar al menos 2 veces para comparar");
                }
                if (DatosGlobales.ColaOfertaAnterior == null || DatosGlobales.ColaOferta == null ||
                    DatosGlobales.ColaDemandaAnterior == null || DatosGlobales.ColaDemanda == null)
                {
                    throw new Exception("Aún no se han generado todas las colas necesarias para comparar");
                }

                Fmr_Comparar ventana = new Fmr_Comparar(DatosGlobales.ColaOfertaAnterior,
                    DatosGlobales.ColaOferta,
                    DatosGlobales.ColaDemandaAnterior,
                    DatosGlobales.ColaDemanda);
                ventana.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Btn_Generar_Click(object sender, EventArgs e)
        {
            try
            {
                int N = 3;
                double t0 = 0;
                double t1 = 3;

                if (indice > 0)
                {
                    if (DatosGlobales.ColaOferta != null)
                        DatosGlobales.ColaOfertaAnterior = DatosGlobales.ColaOferta.Clonar();
                    if (DatosGlobales.ColaDemanda != null)
                        DatosGlobales.ColaDemandaAnterior = DatosGlobales.ColaDemanda.Clonar();
                }
                if (Swth_Editar.Checked)
                {
                    if (Cbo_Ofertantes.SelectedIndex < 0 && Cbo_Demandantes.SelectedIndex < 0)
                    {
                        throw new Exception("Debe seleccionar un ofertante o demandante para editar");
                    }

                    if (string.IsNullOrWhiteSpace(Txt_Alpha.Text) ||
                        string.IsNullOrWhiteSpace(Txt_Beta.Text) ||
                        string.IsNullOrWhiteSpace(Txt_Gamma.Text) ||
                        string.IsNullOrWhiteSpace(Txt_Delta.Text) ||
                        string.IsNullOrWhiteSpace(Txt_Oferta.Text) ||
                        string.IsNullOrWhiteSpace(Txt_Demanda.Text) ||
                        string.IsNullOrWhiteSpace(Txt_TiempoOferta.Text))
                    {
                        throw new Exception("Debe ingresar todos los campos");
                    }

                    if (!double.TryParse(Txt_Alpha.Text, out double alpha) ||
                        !double.TryParse(Txt_Beta.Text, out double beta) ||
                        !double.TryParse(Txt_Gamma.Text, out double gamma) ||
                        !double.TryParse(Txt_Delta.Text, out double delta) ||
                        !double.TryParse(Txt_Oferta.Text, out double ofertaIni) ||
                        !double.TryParse(Txt_Demanda.Text, out double demandaIni) ||
                        !double.TryParse(Txt_TiempoOferta.Text, out double tiempoFinal))
                    {
                        throw new Exception("Revise que todos los valores numéricos sean válidos (use punto decimal)");
                    }

                    Runge_Kutta rk = new Runge_Kutta();
                    (Cola colO, Cola colD) =
                        rk.RK4(t0, tiempoFinal, demandaIni, ofertaIni, N, alpha, beta, gamma, delta);
                    if (colO == null || colD == null)
                        throw new Exception("Error al generar los datos con Runge-Kutta");

                    if (Cbo_Ofertantes.SelectedIndex >= 0)
                    {
                        int pos = Cbo_Ofertantes.SelectedIndex; // 0 CB, 1 LP, 2 TJ
                        var nodoFrente = colO.Dev_FrenteRungeKutta();
                        if (nodoFrente == null)
                            throw new Exception("No se pudo obtener el valor de oferta generado");

                        int valor = nodoFrente.Num;
                        DatosGlobales.ColaOferta.ModificarPosicion(pos, valor);
                    }

                    if (Cbo_Demandantes.SelectedIndex >= 0)
                    {
                        int pos = Cbo_Demandantes.SelectedIndex; // 0 SC, 1 SU, 2 OR
                        var nodoFrente = colD.Dev_FrenteRungeKutta();
                        if (nodoFrente == null)
                            throw new Exception("No se pudo obtener el valor de demanda generado");

                        int valor = nodoFrente.Num;
                        DatosGlobales.ColaDemanda.ModificarPosicion(pos, valor);
                    }

                    MostrarResultadosGenerados(DatosGlobales.ColaOferta, Lsv_MatrizOfertantes);
                    MostrarResultadosGenerados(DatosGlobales.ColaDemanda, Lsv_MatrizDemandantes);

                    MessageBox.Show("Valores modificados con éxito.");
                    indice++;
                    return;
                }
                else
                {
                    DatosGlobales.ColaOferta = new Cola();
                    DatosGlobales.ColaDemanda = new Cola();
                    if (O0_CB <= 0 || O0_LP <= 0 || O0_TJ <= 0)
                        throw new Exception("Los valores iniciales de oferta deben ser mayores a 0");

                    if (D0_SC <= 0 || D0_SU <= 0 || D0_OR <= 0)
                        throw new Exception("Los valores iniciales de demanda deben ser mayores a 0");

                    // Cochabamba
                    Runge_Kutta rk_auto = new Runge_Kutta();
                    Cola colaOferta_CB, colaDemanda_CB;
                    (colaOferta_CB, colaDemanda_CB) = rk_auto.RK4(t0, t1, 0, O0_CB, N, alpha_CB, beta_CB, 0, 0);

                    if (colaOferta_CB == null)
                        throw new Exception("Error al generar datos para Cochabamba");

                    DatosGlobales.ColaOferta_CB = colaOferta_CB;
                    DatosGlobales.ColaOferta.EncolarRungeKutta(colaOferta_CB.Dev_FinalRungeKutta().Num);

                    // La Paz
                    rk_auto = new Runge_Kutta();
                    Cola colaOferta_LP, colaDemanda_LP;
                    (colaOferta_LP, colaDemanda_LP) = rk_auto.RK4(t0, t1, 0, O0_LP, N, alpha_LP, beta_LP, 0, 0);

                    if (colaOferta_LP == null)
                        throw new Exception("Error al generar datos para La Paz");

                    DatosGlobales.ColaOferta_LP = colaOferta_LP;
                    DatosGlobales.ColaOferta.EncolarRungeKutta(colaOferta_LP.Dev_FinalRungeKutta().Num);

                    // Tarija
                    rk_auto = new Runge_Kutta();
                    Cola colaOferta_TJ, colaDemanda_TJ;
                    (colaOferta_TJ, colaDemanda_TJ) = rk_auto.RK4(t0, t1, 0, O0_TJ, N, alpha_TJ, beta_TJ, 0, 0);

                    if (colaOferta_TJ == null)
                        throw new Exception("Error al generar datos para Tarija");

                    DatosGlobales.ColaOferta_TJ = colaOferta_TJ;
                    DatosGlobales.ColaOferta.EncolarRungeKutta(colaOferta_TJ.Dev_FinalRungeKutta().Num);

                    // Santa Cruz
                    rk_auto = new Runge_Kutta();
                    Cola colaOferta_SC, colaDemanda_SC;
                    (colaOferta_SC, colaDemanda_SC) = rk_auto.RK4(t0, t1, D0_SC, 0, N, 0, 0, gamma_SC, delta_SC);

                    if (colaDemanda_SC == null)
                        throw new Exception("Error al generar datos para Santa Cruz");

                    DatosGlobales.ColaDemanda_SC = colaDemanda_SC;
                    DatosGlobales.ColaDemanda.EncolarRungeKutta(colaDemanda_SC.Dev_FinalRungeKutta().Num);

                    // Sucre
                    rk_auto = new Runge_Kutta();
                    Cola colaOferta_SU, colaDemanda_SU;
                    (colaOferta_SU, colaDemanda_SU) = rk_auto.RK4(t0, t1, D0_SU, 0, N, 0, 0, gamma_SU, delta_SU);

                    if (colaDemanda_SU == null)
                        throw new Exception("Error al generar datos para Sucre");

                    DatosGlobales.ColaDemanda_SU = colaDemanda_SU;
                    DatosGlobales.ColaDemanda.EncolarRungeKutta(colaDemanda_SU.Dev_FinalRungeKutta().Num);

                    // Oruro
                    rk_auto = new Runge_Kutta();
                    Cola colaOferta_OR, colaDemanda_OR;
                    (colaOferta_OR, colaDemanda_OR) = rk_auto.RK4(t0, t1, D0_OR, 0, N, 0, 0, gamma_OR, delta_OR);

                    if (colaDemanda_OR == null)
                        throw new Exception("Error al generar datos para Oruro");

                    DatosGlobales.ColaDemanda_OR = colaDemanda_OR;
                    DatosGlobales.ColaDemanda.EncolarRungeKutta(colaDemanda_OR.Dev_FinalRungeKutta().Num);
                    if (DatosGlobales.ColaOferta == null || DatosGlobales.ColaDemanda == null)
                        throw new Exception("Error al crear las colas principales");
                    MostrarResultadosGenerados(DatosGlobales.ColaOferta, Lsv_MatrizOfertantes);
                    MostrarResultadosGenerados(DatosGlobales.ColaDemanda, Lsv_MatrizDemandantes);
                    MessageBox.Show("Valores generados correctamente.");
                    Swth_Editar.Enabled = true;
                    indice++;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
