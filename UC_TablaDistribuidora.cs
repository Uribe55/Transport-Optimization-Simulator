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
using WindowsFormsApp1.Entidades;

namespace WindowsFormsApp1
{
    public partial class UC_TablaDistribuidora : UserControl
    {
        D_Distribuidora dDistrib = new D_Distribuidora();

        int vCodigo_dist = 0;
        int nEstadoGuardar = 0; // 1 = Nuevo, 2 = Actualizar
        public UC_TablaDistribuidora()
        {
            InitializeComponent();
        }
        // ============================================================
        // COMBO DE ORIGENES (FIJOS)
        // ============================================================
        private void CargarOrigenes()
        {
            var origenes = new[]
            {
                new { ID = 1, Nombre = "Cochabamba" },
                new { ID = 2, Nombre = "La Paz" },
                new { ID = 3, Nombre = "Tarija" }
            };

            Cbo_Origen.DataSource = origenes;
            Cbo_Origen.DisplayMember = "Nombre";
            Cbo_Origen.ValueMember = "ID";
            Cbo_Origen.SelectedIndex = -1;
        }
        private void Btn_Nuevo_Click(object sender, EventArgs e)
        {
            nEstadoGuardar = 1;
            LimpiaTexto();
            EstadoTexto(true);
            EstadoBotonesProcesos(true);
            EstadoBotonesPrincipales(false);
            Txt_Nombre.Focus();
        }
        // ============================================================
        // LOAD DEL CONTROL
        // ============================================================
        private void UC_TablaDistribuidora_Load(object sender, EventArgs e)
        {
            CargarOrigenes();
            EstadoTexto(false);
            EstadoBotonesProcesos(false);
            CargarDatos();
        }
        // ============================================================
        // ESTADOS VISUALES
        // ============================================================

        private void LimpiaTexto()
        {
            Txt_Nombre.Clear();
            Txt_Ubicacion.Clear();
            Cbo_Origen.SelectedIndex = -1;
        }

        private void EstadoTexto(bool estado)
        {
            Txt_Nombre.Enabled = estado;
            Txt_Ubicacion.Enabled = estado;
            Cbo_Origen.Enabled = estado;
        }

        private void EstadoBotonesProcesos(bool estado)
        {
            Btn_Guardar.Visible = estado;
            Btn_Cancelar.Visible = estado;
        }

        private void EstadoBotonesPrincipales(bool estado)
        {
            Btn_Nuevo.Enabled = estado;
            Btn_Actualizar.Enabled = estado;
            Btn_Eliminar.Enabled = estado;
            Btn_Limpiar.Enabled = estado;
            Btn_Buscar.Enabled = estado;
            Btn_Volver.Enabled = estado;
        }

        // ============================================================
        // CARGAR DATOS EN LISTVIEW
        // ============================================================

        private void CargarDatos()
        {
            DataTable tabla = dDistrib.Listar();

            Lsv_Distribuidora.Items.Clear();
            Lsv_Distribuidora.Columns.Clear();

            foreach (DataColumn col in tabla.Columns)
                Lsv_Distribuidora.Columns.Add(col.ColumnName, 120);

            foreach (DataRow row in tabla.Rows)
            {
                ListViewItem item = new ListViewItem(row[0].ToString());
                for (int i = 1; i < tabla.Columns.Count; i++)
                    item.SubItems.Add(row[i].ToString());

                Lsv_Distribuidora.Items.Add(item);
            }

            Lsv_Distribuidora.View = View.Details;
            Lsv_Distribuidora.FullRowSelect = true;
            Lsv_Distribuidora.GridLines = true;
        }

        private void Btn_Guardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (Txt_Nombre.Text.Trim() == "")
                {
                    MessageBox.Show("Ingrese el nombre de la distribuidora.");
                    return;
                }

                if (Cbo_Origen.SelectedIndex < 0)
                {
                    MessageBox.Show("Seleccione un origen.");
                    return;
                }

                // Obtener ID seguro (MaterialSkin friendly)
                int origenID = (int)Cbo_Origen.SelectedItem.GetType()
                                 .GetProperty("ID")
                                 .GetValue(Cbo_Origen.SelectedItem);

                E_Distribuidora d = new E_Distribuidora
                {
                    codigo_dist = vCodigo_dist,
                    nom_dist = Txt_Nombre.Text.Trim(),
                    ubicacion = Txt_Ubicacion.Text.Trim(),
                    codigo_origen = origenID,
                    activo = true
                };

                string resp = (nEstadoGuardar == 1)
                    ? dDistrib.Guardar(d)
                    : dDistrib.Actualizar(d);

                if (resp == "OK")
                {
                    MessageBox.Show("Datos guardados correctamente.");
                    CargarDatos();
                    Btn_Cancelar.PerformClick();
                }
                else
                    MessageBox.Show("Error: " + resp);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message);
            }
        }

        private void Btn_Actualizar_Click(object sender, EventArgs e)
        {
            if (vCodigo_dist == 0)
            {
                MessageBox.Show("Seleccione una distribuidora.");
                return;
            }

            nEstadoGuardar = 2;
            EstadoTexto(true);
            EstadoBotonesProcesos(true);
            EstadoBotonesPrincipales(false);
        }

        private void Btn_Eliminar_Click(object sender, EventArgs e)
        {
            if (vCodigo_dist == 0)
            {
                MessageBox.Show("Seleccione una distribuidora.");
                return;
            }

            if (MessageBox.Show("¿Eliminar esta distribuidora?",
                "Confirmar", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                string resp = dDistrib.Eliminar(vCodigo_dist);

                if (resp == "OK")
                {
                    MessageBox.Show("Distribuidora eliminada.");
                    CargarDatos();
                    LimpiaTexto();
                    vCodigo_dist = 0;
                }
                else
                    MessageBox.Show("Error: " + resp);
            }
        }

        private void Btn_Cancelar_Click(object sender, EventArgs e)
        {
            LimpiaTexto();
            EstadoTexto(false);
            EstadoBotonesProcesos(false);
            EstadoBotonesPrincipales(true);
            vCodigo_dist = 0;
            nEstadoGuardar = 0;
        }

        private void Btn_Buscar_Click(object sender, EventArgs e)
        {
            if (Txt_Buscar.Text.Trim() == "")
            {
                MessageBox.Show("Ingrese texto para buscar.");
                return;
            }

            DataTable resultado = dDistrib.Buscar(Txt_Buscar.Text.Trim());

            if (resultado.Rows.Count == 0)
            {
                MessageBox.Show("No se encontraron resultados.");
                return;
            }

            Lsv_Distribuidora.Items.Clear();
            Lsv_Distribuidora.Columns.Clear();

            foreach (DataColumn col in resultado.Columns)
                Lsv_Distribuidora.Columns.Add(col.ColumnName, 120);

            foreach (DataRow row in resultado.Rows)
            {
                ListViewItem item = new ListViewItem(row[0].ToString());
                for (int i = 1; i < resultado.Columns.Count; i++)
                    item.SubItems.Add(row[i].ToString());
                Lsv_Distribuidora.Items.Add(item);
            }

            DataRow fila = resultado.Rows[0];

            vCodigo_dist = Convert.ToInt32(fila["codigo_dist"]);
            Txt_Nombre.Text = fila["nom_dist"].ToString();
            Txt_Ubicacion.Text = fila["ubicacion"].ToString();
            Cbo_Origen.SelectedValue = Convert.ToInt32(fila["codigo_origen"]);
        }

        private void Btn_Volver_Click(object sender, EventArgs e)
        {
            Txt_Buscar.Clear();
            LimpiaTexto();
            vCodigo_dist = 0;
            CargarDatos();
        }

        private void Lsv_Distribuidora_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Lsv_Distribuidora.SelectedItems.Count == 0) return;

            ListViewItem sel = Lsv_Distribuidora.SelectedItems[0];

            vCodigo_dist = Convert.ToInt32(sel.SubItems[0].Text);
            Txt_Nombre.Text = sel.SubItems[1].Text;
            Txt_Ubicacion.Text = sel.SubItems[2].Text;
            Cbo_Origen.SelectedValue = Convert.ToInt32(sel.SubItems[3].Text);
        }

        private void Btn_Limpiar_Click(object sender, EventArgs e)
        {
                if (MessageBox.Show(
            "¿Seguro que desea LIMPIAR TODAS las distribuidoras?\n\n" +
            "Esto eliminará todos los registros y restaurará las distribuidoras base.",
            "Confirmar",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    string resp = dDistrib.LimpiarTabla();

                    if (resp == "OK")
                    {
                        MessageBox.Show("Tabla limpiada y datos base restaurados.");

                        CargarDatos();       // actualizar el ListView
                        LimpiaTexto();       // campos vacíos
                        Txt_Buscar.Clear();  // limpiar búsqueda
                        vCodigo_dist = 0;    // reset ID seleccionado
                    }
                    else
                    {
                        MessageBox.Show("Error: " + resp);
                    }
                }
        }

        private void Btn_Reporte_Click(object sender, EventArgs e)
        {

        }
    }
}
