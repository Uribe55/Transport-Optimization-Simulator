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
    public partial class UC_TablaDestino : UserControl
    {
        D_Destino dDestino = new D_Destino();

        int vCodigo_dest = 0;
        int nEstadoGuardar = 0;  // 1=Nuevo, 2=Actualizar
        public UC_TablaDestino()
        {
            InitializeComponent();
        }

        // ============================================================
        // BOTÓN NUEVO
        // ============================================================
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
        // LOAD
        // ============================================================
        private void UC_TablaDestino_Load(object sender, EventArgs e)
        {
            CargarDestinosFijos();
            EstadoTexto(false);
            EstadoBotonesProcesos(false);
            CargarDatos();
        }
        // ============================================================
        // CARGAR DESTINOS FIJOS (4,5,6)
        // ============================================================

        private void CargarDestinosFijos()
        {
            var destinos = new[]
            {
                new { ID = 4, Nombre = "Santa Cruz" },
                new { ID = 5, Nombre = "Sucre" },
                new { ID = 6, Nombre = "Oruro" }
            };

            Cbo_Destino.DataSource = destinos;
            Cbo_Destino.DisplayMember = "Nombre";
            Cbo_Destino.ValueMember = "ID";
            Cbo_Destino.SelectedIndex = -1;
        }
        // ============================================================
        // CARGAR DATOS EN LISTVIEW
        // ============================================================

        private void CargarDatos()
        {
            DataTable tabla = dDestino.Listar();

            // Solo mostrar los destinos creados (no los fijos)
            DataView vista = new DataView(tabla);
            vista.RowFilter = "codigo_dest > 3";

            Lsv_Destino.Items.Clear();
            Lsv_Destino.Columns.Clear();

            foreach (DataColumn col in vista.Table.Columns)
                Lsv_Destino.Columns.Add(col.ColumnName, 130);

            foreach (DataRowView row in vista)
            {
                ListViewItem item = new ListViewItem(row[0].ToString());
                for (int i = 1; i < vista.Table.Columns.Count; i++)
                    item.SubItems.Add(row[i].ToString());

                Lsv_Destino.Items.Add(item);
            }

            Lsv_Destino.View = View.Details;
            Lsv_Destino.FullRowSelect = true;
            Lsv_Destino.GridLines = true;
        }

        // ============================================================
        // ESTADOS VISUALES
        // ============================================================

        private void LimpiaTexto()
        {
            Txt_Nombre.Clear();
            Txt_Ubicacion.Clear();
            Cbo_Destino.SelectedIndex = -1;
        }

        private void EstadoTexto(bool estado)
        {
            Txt_Nombre.Enabled = estado;
            Txt_Ubicacion.Enabled = estado;
            Cbo_Destino.Enabled = estado;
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
            Btn_Buscar.Enabled = estado;
            Btn_Volver.Enabled = estado;
            Btn_Limpiar.Enabled = estado;
        }

        private void Btn_Guardar_Click(object sender, EventArgs e)
        {
            try
            {
                if (Txt_Nombre.Text.Trim() == "")
                {
                    MessageBox.Show("Ingrese el nombre del destino.");
                    return;
                }

                if (Cbo_Destino.SelectedIndex < 0)
                {
                    MessageBox.Show("Seleccione destino final (4, 5 o 6).");
                    return;
                }

                int destinoFinal = (int)Cbo_Destino.SelectedItem
                                   .GetType()
                                   .GetProperty("ID")
                                   .GetValue(Cbo_Destino.SelectedItem);

                E_Destino d = new E_Destino
                {
                    codigo_dest = vCodigo_dest,
                    nom_dest = Txt_Nombre.Text.Trim(),
                    ubicacion = Txt_Ubicacion.Text.Trim(),
                    codigo_destino_final = destinoFinal,
                    activo = true
                };

                string resp = (nEstadoGuardar == 1)
                    ? dDestino.Guardar(d)
                    : dDestino.Actualizar(d);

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
        // ============================================================
        // BOTÓN ACTUALIZAR
        // ============================================================
        private void Btn_Actualizar_Click(object sender, EventArgs e)
        {
            if (vCodigo_dest == 0)
            {
                MessageBox.Show("Seleccione un destino.");
                return;
            }

            nEstadoGuardar = 2;

            EstadoTexto(true);
            EstadoBotonesProcesos(true);
            EstadoBotonesPrincipales(false);
        }
        // ============================================================
        // BOTÓN ELIMINAR
        // ============================================================
        private void Btn_Eliminar_Click(object sender, EventArgs e)
        {
            if (vCodigo_dest == 0)
            {
                MessageBox.Show("Seleccione un destino.");
                return;
            }

            if (MessageBox.Show("¿Eliminar destino?",
                "Confirmar", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                string resp = dDestino.Eliminar(vCodigo_dest);

                if (resp == "OK")
                {
                    MessageBox.Show("Destino eliminado.");
                    CargarDatos();
                    LimpiaTexto();
                    vCodigo_dest = 0;
                }
                else
                    MessageBox.Show("Error: " + resp);
            }
        }
        // ============================================================
        // BOTÓN CANCELAR
        // ============================================================
        private void Btn_Cancelar_Click(object sender, EventArgs e)
        {
            LimpiaTexto();
            EstadoTexto(false);
            EstadoBotonesProcesos(false);
            EstadoBotonesPrincipales(true);
            vCodigo_dest = 0;
            nEstadoGuardar = 0;
        }
        // ============================================================
        // BOTÓN BUSCAR
        // ============================================================
        private void Btn_Buscar_Click(object sender, EventArgs e)
        {
            if (Txt_Buscar.Text.Trim() == "")
            {
                MessageBox.Show("Ingrese texto para buscar.");
                return;
            }

            DataTable resultado = dDestino.Buscar(Txt_Buscar.Text);

            if (resultado.Rows.Count == 0)
            {
                MessageBox.Show("No se encontraron resultados.");
                return;
            }

            Lsv_Destino.Items.Clear();
            Lsv_Destino.Columns.Clear();

            foreach (DataColumn col in resultado.Columns)
                Lsv_Destino.Columns.Add(col.ColumnName, 120);

            foreach (DataRow row in resultado.Rows)
            {
                ListViewItem item = new ListViewItem(row[0].ToString());
                for (int i = 1; i < resultado.Columns.Count; i++)
                    item.SubItems.Add(row[i].ToString());

                Lsv_Destino.Items.Add(item);
            }

            DataRow f = resultado.Rows[0];
            vCodigo_dest = Convert.ToInt32(f["codigo_dest"]);

            Txt_Nombre.Text = f["nom_dest"].ToString();
            Txt_Ubicacion.Text = f["ubicacion"].ToString();
            Cbo_Destino.SelectedValue = Convert.ToInt32(f["codigo_destino_final"]);
        }
        // ============================================================
        // BOTÓN VOLVER
        // ============================================================
        private void Btn_Volver_Click(object sender, EventArgs e)
        {
            Txt_Buscar.Clear();
            LimpiaTexto();
            vCodigo_dest = 0;
            CargarDatos();
        }

        private void Btn_Limpiar_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Desea limpiar todos los destinos agregados?",
                 "Confirmar",
                 MessageBoxButtons.YesNo,
                 MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                string resp = dDestino.LimpiarTabla();

                if (resp == "OK")
                {
                    MessageBox.Show("Datos eliminados correctamente.");
                    CargarDatos();
                    LimpiaTexto();
                    vCodigo_dest = 0;
                }
                else
                    MessageBox.Show("Error: " + resp);
            }
        }

        private void Lsv_Destino_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Lsv_Destino.SelectedItems.Count == 0) return;

            ListViewItem sel = Lsv_Destino.SelectedItems[0];

            vCodigo_dest = Convert.ToInt32(sel.SubItems[0].Text);
            Txt_Nombre.Text = sel.SubItems[1].Text;
            Txt_Ubicacion.Text = sel.SubItems[2].Text;
            Cbo_Destino.SelectedValue = Convert.ToInt32(sel.SubItems[3].Text);
        }
    }
}
