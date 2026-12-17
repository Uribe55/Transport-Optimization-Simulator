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
    public partial class UC_TablaUsuario : UserControl
    {
        D_Cliente dCliente = new D_Cliente();
        int vCodigo_clie = 0;
        int nEstadoGuardar = 0;
        public UC_TablaUsuario()
        {
            InitializeComponent();
        }
        // ============================================================
        // CARGA FIJA DE COMBOS (SIN BASE DE DATOS)
        // ============================================================
        private void CargarOrigenDestinoFijos()
        {
            // Orígenes
            var origenes = new[] {
                new { ID = 1, Nombre = "Cochabamba" },
                new { ID = 2, Nombre = "La Paz" },
                new { ID = 3, Nombre = "Tarija" }
            };

            Cbo_Origen.DataSource = origenes;
            Cbo_Origen.DisplayMember = "Nombre";
            Cbo_Origen.ValueMember = "ID";
            Cbo_Origen.SelectedIndex = -1;

            // Destinos
            var destinos = new[] {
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
        // MÉTODOS DE INTERFAZ
        // ============================================================
        private void LimpiaTexto()
        {
            Txt_Nombre.Clear();
            Txt_ApPat.Clear();
            Txt_ApMat.Clear();
            Txt_Kg.Clear();
            Txt_CantidadPaquetes.Clear();
            Cbo_Origen.SelectedIndex = -1;
            Cbo_Destino.SelectedIndex = -1;
        }

        private void EstadoTexto(bool estado)
        {
            Txt_Nombre.Enabled = estado;
            Txt_ApPat.Enabled = estado;
            Txt_ApMat.Enabled = estado;
            Dtp_Fecha.Enabled = estado;
            Txt_Kg.Enabled = estado;
            Txt_CantidadPaquetes.Enabled = estado;
            Cbo_Origen.Enabled = estado;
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
            //btnForm.Enabled = estado;
            //Btn_Salir.Enabled = estado;
            Btn_Limpiar.Enabled = estado;
        }
        public void RecargarDesdeFormulario()
        {
            CargarDatos();
        }
        private void CargarDatos()
        {
            DataTable tabla = dCliente.Listar();

            Lsv_BaseDatos.Items.Clear();
            Lsv_BaseDatos.Columns.Clear();

            foreach (DataColumn col in tabla.Columns)
                Lsv_BaseDatos.Columns.Add(col.ColumnName, 120);

            foreach (DataRow row in tabla.Rows)
            {
                ListViewItem item = new ListViewItem(row[0].ToString());
                for (int i = 1; i < tabla.Columns.Count; i++)
                    item.SubItems.Add(row[i].ToString());

                Lsv_BaseDatos.Items.Add(item);
            }

            Lsv_BaseDatos.View = View.Details;
            Lsv_BaseDatos.FullRowSelect = true;
            Lsv_BaseDatos.GridLines = true;
        }
        // ============================================================
        // FORM LOAD
        // ============================================================
        private void UC_TablaUsuario_Load(object sender, EventArgs e)
        {
            CargarOrigenDestinoFijos();   // ✔ correcto
            CargarDatos();
            EstadoTexto(false);
            EstadoBotonesProcesos(false);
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

        private void Btn_Actualizar_Click(object sender, EventArgs e)
        {
            if (vCodigo_clie == 0)
            {
                MessageBox.Show("Seleccione un cliente.");
                return;
            }

            nEstadoGuardar = 2;
            EstadoTexto(true);
            EstadoBotonesProcesos(true);
            EstadoBotonesPrincipales(false);
        }

        private void Btn_Eliminar_Click(object sender, EventArgs e)
        {
            if (vCodigo_clie == 0)
            {
                MessageBox.Show("Seleccione un cliente.");
                return;
            }

            if (MessageBox.Show("¿Está seguro?", "Eliminar", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                string resp = dCliente.Eliminar(vCodigo_clie);

                if (resp == "OK")
                {
                    MessageBox.Show("Cliente eliminado.");
                    CargarDatos();
                    LimpiaTexto();
                    vCodigo_clie = 0;
                }
                else
                    MessageBox.Show("Error: " + resp);
            }
        }

        private void Btn_Limpiar_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Seguro que desea limpiar TODOS los datos?\nEsto reiniciará la numeración.",
               "Confirmar",
               MessageBoxButtons.YesNo,
               MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                string respuesta = dCliente.LimpiarTabla();

                if (respuesta == "OK")
                {
                    MessageBox.Show("Tabla limpiada.");
                    CargarDatos();
                    LimpiaTexto();
                    Txt_Buscar.Clear();
                    vCodigo_clie = 0;
                }
                else
                    MessageBox.Show("Error: " + respuesta);
            }
        }

        private void Lsv_BaseDatos_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Lsv_BaseDatos.SelectedItems.Count == 0) return;

            ListViewItem sel = Lsv_BaseDatos.SelectedItems[0];

            vCodigo_clie = Convert.ToInt32(sel.SubItems[0].Text);
            Txt_Nombre.Text = sel.SubItems[1].Text;
            Txt_ApPat.Text = sel.SubItems[2].Text;
            Txt_ApMat.Text = sel.SubItems[3].Text;
            Dtp_Fecha.Value = Convert.ToDateTime(sel.SubItems[4].Text);
            Txt_Kg.Text = sel.SubItems[5].Text;
            Txt_CantidadPaquetes.Text = sel.SubItems[6].Text;
            Cbo_Origen.SelectedValue = Convert.ToInt32(sel.SubItems[7].Text);
            Cbo_Destino.SelectedValue = Convert.ToInt32(sel.SubItems[8].Text);
        }

        private void Btn_Guardar_Click(object sender, EventArgs e)
        {
            try
            {
                // Validación correcta
                if (Cbo_Origen.SelectedIndex < 0)
                {
                    MessageBox.Show("Seleccione un origen.");
                    return;
                }

                if (Cbo_Destino.SelectedIndex < 0)
                {
                    MessageBox.Show("Seleccione un destino.");
                    return;
                }

                // Obtener ID correctamente del objeto (MaterialSkin seguro)
                int origenID = (int)Cbo_Origen.SelectedItem
                               .GetType().GetProperty("ID")
                               .GetValue(Cbo_Origen.SelectedItem);

                int destinoID = (int)Cbo_Destino.SelectedItem
                                .GetType().GetProperty("ID")
                                .GetValue(Cbo_Destino.SelectedItem);

                E_Cliente c = new E_Cliente
                {
                    codigo_clie = vCodigo_clie,
                    nombre_clie = Txt_Nombre.Text.Trim(),
                    apat_clie = Txt_ApPat.Text.Trim(),
                    amat_clie = Txt_ApMat.Text.Trim(),
                    fecha_clie = Dtp_Fecha.Value,
                    peso = decimal.Parse(Txt_Kg.Text),
                    cantidad = int.Parse(Txt_CantidadPaquetes.Text),
                    codigo_origen = origenID,
                    codigo_destino = destinoID,
                    activo = true
                };

                string resp = (nEstadoGuardar == 1)
                    ? dCliente.Guardar(c)
                    : dCliente.Actualizar(c);

                if (resp != "OK")
                {
                    MessageBox.Show("Error al guardar: " + resp);
                    return;
                }

                MessageBox.Show("Datos guardados correctamente.");
                CargarDatos();
                Btn_Cancelar.PerformClick();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message);
            }
        }

        private void Btn_Cancelar_Click(object sender, EventArgs e)
        {
            LimpiaTexto();
            EstadoTexto(false);
            EstadoBotonesProcesos(false);
            EstadoBotonesPrincipales(true);
            nEstadoGuardar = 0;
            vCodigo_clie = 0;
        }

        private void Btn_Volver_Click(object sender, EventArgs e)
        {
            Txt_Buscar.Clear();
            CargarDatos();
            LimpiaTexto();
            vCodigo_clie = 0;
        }

        private void Btn_Buscar_Click(object sender, EventArgs e)
        {
            if (Txt_Buscar.Text.Trim() == "")
            {
                MessageBox.Show("Ingrese texto.");
                return;
            }

            DataTable resultado = dCliente.Buscar(Txt_Buscar.Text.Trim());

            if (resultado.Rows.Count == 0)
            {
                MessageBox.Show("No se encontraron resultados.");
                return;
            }

            Lsv_BaseDatos.Items.Clear();
            Lsv_BaseDatos.Columns.Clear();

            foreach (DataColumn col in resultado.Columns)
                Lsv_BaseDatos.Columns.Add(col.ColumnName, 120);

            foreach (DataRow row in resultado.Rows)
            {
                ListViewItem item = new ListViewItem(row[0].ToString());
                for (int i = 1; i < resultado.Columns.Count; i++)
                    item.SubItems.Add(row[i].ToString());

                Lsv_BaseDatos.Items.Add(item);
            }

            // Cargar primer resultado
            DataRow fila = resultado.Rows[0];

            vCodigo_clie = Convert.ToInt32(fila["codigo_clie"]);
            Txt_Nombre.Text = fila["nombre_clie"].ToString();
            Txt_ApPat.Text = fila["apat_clie"].ToString();
            Txt_ApMat.Text = fila["amat_clie"].ToString();
            Dtp_Fecha.Value = Convert.ToDateTime(fila["fecha_clie"]);
            Txt_Kg.Text = fila["peso"].ToString();
            Txt_CantidadPaquetes.Text = fila["cantidad"].ToString();
            Cbo_Origen.SelectedValue = Convert.ToInt32(fila["codigo_origen"]);
            Cbo_Destino.SelectedValue = Convert.ToInt32(fila["codigo_destino"]);
        }

        private void Btn_Reporte_Click(object sender, EventArgs e)
        {

        }
    }
}
