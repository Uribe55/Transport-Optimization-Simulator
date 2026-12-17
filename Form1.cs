using MaterialSkin;
using MaterialSkin.Controls;
using Metodos_de_Transportes;
using ScottPlot.Palettes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp1.Datos;
using WindowsFormsApp1.Entidades;

namespace WindowsFormsApp1
{
    public partial class Fmr_Principal : MaterialForm
    {
        D_Cliente dCliente = new D_Cliente();
        int vCodigo_clie = 0;
        int nEstadoGuardar = 0;
        #region "Variables Globales Para la Navegacion de tab_Transporte"
        private Pila pilaNavegacionT;
        private Dictionary<int, UserControl> instanciasVistasT;
        private Cola clientes; int codigoCliente;
        private int vistaActualT;
        #endregion

        #region "Variables Globales Para la Navegacion de tab_BaseDatos"
        private Pila pilaNavegacionBD;
        private Dictionary<int, UserControl> instanciasVistasBD;
        private int vistaActualBD;
        #endregion
        public Fmr_Principal()
        {
            InitializeComponent();

            //this.Size = new Size(850, 600);

            #region "Configuracion de MaterialSkin"
            var materialSkinManager = MaterialSkinManager.Instance;
            materialSkinManager.AddFormToManage(this);
            materialSkinManager.Theme = MaterialSkinManager.Themes.LIGHT;
            materialSkinManager.ColorScheme = new ColorScheme(
                Primary.Grey800,
                Primary.Grey900,
                Primary.Grey600,
                Accent.Blue200,
                TextShade.WHITE
            );
            #endregion

            InicializarNavegacionT();
            InicializarNavegacionBD();

            // Ya no usamos VerificarVacio para manejar estados de botones
            clientes = new Cola();
            codigoCliente = 0;
        }
        private UC_TablaUsuario ObtenerUCTablaUsuario()
        {
            if (instanciasVistasBD != null &&
            instanciasVistasBD.ContainsKey(1))
            {
                return instanciasVistasBD[1] as UC_TablaUsuario;
            }
            return null;
        }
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
        #region "Configuracion de Navegacion en Transporte"
        private void InicializarNavegacionT()
        {
            pilaNavegacionT = new Pila();
            instanciasVistasT = new Dictionary<int, UserControl>();
            vistaActualT = 1;

            Btn_Continuar.Click += Btn_Continuar_Click;
            Btn_Volver.Click += Btn_Volver_Click;

            MostrarT(1);
        }

        private void Btn_Continuar_Click(object sender, EventArgs e)
        {
            int vistaSiguiente = GetVistaSiguienteT(vistaActualT);

            if (vistaSiguiente != -1)
            {
                pilaNavegacionT.Apilar(vistaActualT);
                MostrarT(vistaSiguiente);
            }
        }

        private void Btn_Volver_Click(object sender, EventArgs e)
        {
            if (!pilaNavegacionT.PilaVacia())
            {
                NodoPila anterior = pilaNavegacionT.Desapilar();
                MostrarT(anterior.Numero);
            }
            else
            {
                MessageBox.Show("No hay vistas anteriores para volver", "Información",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private int GetVistaSiguienteT(int vistaActual)
        {
            switch (vistaActual)
            {
                case 1:
                    return 2;
                case 2:
                    return 3;
                case 3:
                    return 4;
                case 4:
                    return 5;
                case 5:
                    return 6;
                default:
                    return -1;
            }
        }

        private void MostrarT(int vista)
        {
            panel1.Controls.Clear();
            vistaActualT = vista;

            if (!instanciasVistasT.ContainsKey(vista))
            {
                instanciasVistasT[vista] = CrearVistaT(vista);
            }

            UserControl view = instanciasVistasT[vista];
            view.Dock = DockStyle.Fill;
            panel1.Controls.Add(view);

            ActualizarBotonesNavegacionT(vista);
        }

        private UserControl CrearVistaT(int viewId)
        {
            switch (viewId)
            {
                case 1:
                    return new UC_Seleccion();
                case 2:
                    return new UC_OfertaDemanda();
                case 3:
                    return new UC_MatrizCij();
                case 4:
                    return new UC_MatrizXij();
                case 5:
                    return new UC_Graficas();
                case 6:
                    return new UC_Resultados();
                default:
                    return null;
            }
        }

        private void ActualizarBotonesNavegacionT(int vistaActual)
        {
            Btn_Volver.Enabled = !pilaNavegacionT.PilaVacia();

            if (vistaActual == 6)
            {
                Btn_Continuar.Enabled = false;
            }
            else
            {
                Btn_Continuar.Enabled = true;
            }
        }
        #endregion

        #region "Configuracion de Navegacion en Base de Datos"
        private void InicializarNavegacionBD()
        {
            pilaNavegacionBD = new Pila();
            instanciasVistasBD = new Dictionary<int, UserControl>();
            vistaActualBD = 1;

            Btn_ContinuarBD.Click += Btn_ContinuarBD_Click;
            Btn_VolverBD.Click += Btn_VolverBD_Click;

            MostrarBD(1);
        }

        private void Btn_ContinuarBD_Click(object sender, EventArgs e)
        {
            int vistaSiguiente = GetVistaSiguienteBD(vistaActualBD);

            if (vistaActualT == 2 && vistaSiguiente == 3)
            {
                // Obtener instancia de UC_MatrizCij
                UC_MatrizCij matrizCij = (UC_MatrizCij)instanciasVistasT[3];

                if (!matrizCij.GetCijListo())
                {
                    MessageBox.Show("Primero debe completar toda la matriz Cij.");
                    return;
                }
            }

            if (vistaSiguiente != -1)
            {
                pilaNavegacionBD.Apilar(vistaActualBD);
                MostrarBD(vistaSiguiente);
            }
        }

        private void Btn_VolverBD_Click(object sender, EventArgs e)
        {
            if (!pilaNavegacionBD.PilaVacia())
            {
                NodoPila anterior = pilaNavegacionBD.Desapilar();
                MostrarBD(anterior.Numero);
            }
            else
            {
                MessageBox.Show("No hay vistas anteriores para volver", "Información",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private int GetVistaSiguienteBD(int vistaActual)
        {
            switch (vistaActual)
            {
                case 1:
                    return 2;
                case 2:
                    return 3;
                case 3:
                    return 4;
                case 4:
                    return 5;
                default:
                    return -1;
            }
        }

        private void MostrarBD(int vista)
        {
            panel2.Controls.Clear();
            vistaActualBD = vista;

            if (!instanciasVistasBD.ContainsKey(vista))
            {
                instanciasVistasBD[vista] = CrearVistaBD(vista);
            }

            UserControl view = instanciasVistasBD[vista];
            view.Dock = DockStyle.Fill;
            panel2.Controls.Add(view);

            ActualizarBotonesNavegacionBD(vista);
        }

        private UserControl CrearVistaBD(int viewId)
        {
            switch (viewId)
            {
                case 1:
                    return new UC_TablaUsuario();
                case 2:
                    return new UC_TablaDistribuidora();
                case 3:
                    return new UC_TablaDestino();
                case 4:
                    return new UC_ResultadosBD();
                default:
                    return null;
            }
        }

        private void ActualizarBotonesNavegacionBD(int vistaActual)
        {
            Btn_VolverBD.Enabled = !pilaNavegacionBD.PilaVacia();

            if (vistaActual == 4)
            {
                Btn_ContinuarBD.Enabled = false;
            }
            else
            {
                Btn_ContinuarBD.Enabled = true;
            }
        }
        #endregion
        private void Form1_Load(object sender, EventArgs e)
        {
            ConfigurarTxts();
            CargarOrigenDestinoFijos();   // ✔ correcto                
            // ListView del propio form (si lo usas)
            // 👉 Ya no manejamos estados de Btn_ConfirmarEnvio según texto
        }
        #region "Configuracion de tab_Cliente" 
        private void Btn_ConfirmarEnvio_Click(object sender, EventArgs e)
        {
            try
            {
                // ============================
                // 1) Validar campos de texto
                // ============================
                if (string.IsNullOrWhiteSpace(Txt_Nombre.Text) ||
                    string.IsNullOrWhiteSpace(Txt_ApPat.Text) ||
                    string.IsNullOrWhiteSpace(Txt_ApMat.Text) ||
                    string.IsNullOrWhiteSpace(Txt_Kg.Text) ||
                    string.IsNullOrWhiteSpace(Txt_CantidadPaquetes.Text))
                {
                    MessageBox.Show("Complete todos los campos del cliente.",
                                    "Validación",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
                    return;
                }

                if (Cbo_Origen.SelectedIndex < 0)
                {
                    MessageBox.Show("Seleccione un origen.",
                                    "Validación",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
                    return;
                }

                if (Cbo_Destino.SelectedIndex < 0)
                {
                    MessageBox.Show("Seleccione un destino.",
                                    "Validación",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
                    return;
                }

                // ============================
                // 2) Validar números y rangos
                // ============================
                if (!decimal.TryParse(Txt_Kg.Text, out decimal peso))
                {
                    MessageBox.Show("El peso debe ser numérico.",
                                    "Validación",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
                    return;
                }

                if (!int.TryParse(Txt_CantidadPaquetes.Text, out int cantidad))
                {
                    MessageBox.Show("La cantidad debe ser numérica.",
                                    "Validación",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);
                    return;
                }

                if (peso < 1 || peso > 500)
                {
                    throw new Exception("El peso debe estar entre 1 y 500 Kg.");
                }

                if (cantidad < 1 || cantidad > 50)
                {
                    throw new Exception("La cantidad debe estar entre 1 y 50 encomiendas.");
                }

                // ============================
                // 3) Obtener IDs de origen/destino para la BD
                // ============================
                int origenID = (int)Cbo_Origen.SelectedItem
                               .GetType().GetProperty("ID")
                               .GetValue(Cbo_Origen.SelectedItem);

                int destinoID = (int)Cbo_Destino.SelectedItem
                                .GetType().GetProperty("ID")
                                .GetValue(Cbo_Destino.SelectedItem);

                // ============================
                // 4) Armar entidad E_Cliente
                // ============================
                E_Cliente c = new E_Cliente
                {
                    // codigo_clie lo maneja la BD (serial)
                    nombre_clie = Txt_Nombre.Text.Trim(),
                    apat_clie = Txt_ApPat.Text.Trim(),
                    amat_clie = Txt_ApMat.Text.Trim(),
                    fecha_clie = Dtp_Fecha.Value,
                    peso = peso,
                    cantidad = cantidad,
                    codigo_origen = origenID,
                    codigo_destino = destinoID,
                    activo = true
                };

                // ============================
                // 5) Guardar SIEMPRE como nuevo en la BD
                // ============================
                string resp = dCliente.Guardar(c);

                if (resp != "OK")
                {
                    MessageBox.Show("Error al guardar en la base de datos: " + resp,
                                    "Error",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);
                    return;
                }

                // ============================
                // 6) Encolar en la estructura para el modelo de transporte
                //    (mantengo tu lógica original de índices)
                // ============================
                int origen = (Cbo_Origen.SelectedIndex == 0) ? 1 :
                             (Cbo_Origen.SelectedIndex == 1) ? 2 : 3;

                int destino = (Cbo_Destino.SelectedIndex == 0) ? 1 :
                              (Cbo_Destino.SelectedIndex == 1) ? 2 : 3;

                clientes.EncolarCliente(
                    codigoCliente++,
                    Txt_Nombre.Text,
                    Txt_ApPat.Text,
                    Txt_ApMat.Text,
                    (int)peso,
                    cantidad,
                    Dtp_Fecha.Value,
                    origen,
                    destino
                );

                // Habilitar tabs si quieres que solo se pueda acceder tras registrar
                tab_Transporte.Enabled = true;
                tab_BaseDatos.Enabled = true;

                // ============================
                // 7) Actualizar vistas de datos
                // ============================
                // ListView del propio formulario (si lo estás usando)

                // ListView del UC_TablaUsuario en tab_BaseDatos
                UC_TablaUsuario ucTabla = ObtenerUCTablaUsuario();
                if (ucTabla != null)
                {
                    ucTabla.RecargarDesdeFormulario();
                }

                // ============================
                // 8) Limpiar y enfocar
                // ============================
                MessageBox.Show("Cliente registrado correctamente.",
                                "Éxito",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);

                Refrescar();
                Txt_Nombre.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al confirmar el envío: " + ex.Message,
                                "Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }
        private void ConfigurarTxts()
        {
            ExepcionesTxt(Txt_Nombre, Txt_ApPat, true);
            ExepcionesTxt(Txt_ApPat, Txt_ApMat, true);
            ExepcionesTxt(Txt_ApMat, Txt_Kg, true);
            ExepcionesTxt(Txt_Kg, Txt_CantidadPaquetes, false);
            ExepcionesTxt(Txt_CantidadPaquetes, null, false);
        }
        private void ExepcionesTxt(MaterialTextBox2 txt, MaterialTextBox2 txtSiguiente, bool flag)
        {
            if (flag == true)
            {
                txt.KeyPress += (s, e) =>
                {
                    if (e.KeyChar == 13)
                    {
                        txtSiguiente.Focus();
                    }
                    else
                    {
                        if (e.KeyChar == 8 || e.KeyChar == 32 || (e.KeyChar >= 65 && e.KeyChar <= 90) || (e.KeyChar >= 97 && e.KeyChar <= 122))
                        {
                            e.Handled = false;
                        } 
                        else
                        {
                            e.Handled = true;
                        }
                    }
                };
            }
            else
            {
                txt.KeyPress += (s, e) =>
                {
                    if (e.KeyChar == 13)
                    {
                        txtSiguiente.Focus();
                    }
                    else
                    {
                        if (e.KeyChar == 8 || (e.KeyChar >= 48 && e.KeyChar <= 57))
                        {
                            e.Handled = false;
                        }
                        else
                        {
                            e.Handled = true;
                        }
                    }
                };
            }
        }
        private void Refrescar()
        {
            Txt_Nombre.Clear();
            Txt_ApPat.Clear();
            Txt_ApMat.Clear();
            Txt_Kg.Clear();
            Txt_CantidadPaquetes.Clear();
            Dtp_Fecha.Value = DateTime.Today;
            Cbo_Origen.SelectedIndex = -1;
            Cbo_Destino.SelectedIndex = -1;
        }
        #endregion
        private void TabCrl_Principal_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (TabCrl_Principal.SelectedIndex == 3)
            {
                Application.Exit();
            }
        }
        #region "Controles Inicializados" 
        private void TodosLosTextBox_TextChanged(object sender, EventArgs e)
        {
            tab_Transporte.Enabled = true;
            tab_BaseDatos.Enabled = true;
        }
        private void Txt_Ano_Click(object sender, EventArgs e)
        {

        }

        private void Txt_Dia_Click(object sender, EventArgs e)
        {

        }

        private void Txt_Mes_Click(object sender, EventArgs e)
        {

        }

        private void tab_Usuario_Click(object sender, EventArgs e)
        {

        }
        #endregion

        private void Btn_Refrescar_Click(object sender, EventArgs e)
        {
            Refrescar();
            Txt_Nombre.Focus();
        }
    }
}
