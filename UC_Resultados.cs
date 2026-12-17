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
    public partial class UC_Resultados : UserControl
    {
        public UC_Resultados()
        {
            InitializeComponent();
        }

        private void Lbl_ZOptimo_Click(object sender, EventArgs e)
        {

        }

        private void materialLabel1_Click(object sender, EventArgs e)
        {

        }

        private void Lbl_Comparar_Click(object sender, EventArgs e)
        {
            

            if (DatosGlobales.MatrizCostos == null)
            {
                MessageBox.Show("No existe matriz cargada.");
                return;
            }


            Lista matriz = DatosGlobales.MatrizCostos;
            
            matriz.InsertarOfertasDemandas( DatosGlobales.ColaOferta, DatosGlobales.ColaDemanda);
            if (!matriz.MatrizValida(3, 3))
            {
                MessageBox.Show("La matriz NO tiene ofertas o demandas cargadas. Debe ingresar los valores antes de comparar.");
                return;
            }

            int filas = 3;
            int columnas = 3;

            int zVogel = 0;
            int zENO = 0;
            int tipo = 1;

            if (matriz.EstaBalanceado())
            {
                tipo = 1;

                zVogel = matriz.MetodoVogel(filas, columnas, tipo);
                matriz.NavegarListaXij(Lst_Vogel);

                matriz.InsertarOfertasDemandas(DatosGlobales.ColaOferta, DatosGlobales.ColaDemanda);
                matriz.ReiniciarEstados(columnas, filas, tipo);
                zENO = matriz.MetodoEsquinaNoroeste(filas, columnas);
                matriz.NavegarListaXij(Lst_ENO);
            }
            else
            {
                var (diferencia, tipoDesb) = matriz.DiferenciaBalanceo();
                tipo = tipoDesb;

                if (tipo == 2)
                {
                    matriz.ConstruirDesbalanceoOfertas(diferencia);

                    zVogel = matriz.MetodoVogel(filas, columnas, tipo);
                    matriz.NavegarListaXij_Ofertas(Lst_Vogel, lblBalanceo);

                    matriz.InsertarOfertasDemandas(DatosGlobales.ColaOferta, DatosGlobales.ColaDemanda);
                    matriz.ReiniciarEstados(filas, columnas + 1, tipo);
                    zENO = matriz.MetodoEsquinaNoroeste_Ofertas(filas, columnas);
                    matriz.NavegarListaXij_Ofertas(Lst_ENO,lblBalanceoENO);
                }
                else
                {
                    matriz.ConstruirDesbalanceoDemanda(diferencia);

                    zVogel = matriz.MetodoVogel(filas, columnas, tipo);
                    matriz.NavegarListaXij_Demanda(Lst_Vogel,lblBalanceo);

                    matriz.InsertarOfertasDemandas(DatosGlobales.ColaOferta, DatosGlobales.ColaDemanda);
                    matriz.ReiniciarEstados(filas + 1, columnas, tipo);
                    zENO = matriz.MetodoEsquinaNoroeste_Demanda(filas, columnas);
                    matriz.NavegarListaXij_Demanda(Lst_ENO,lblBalanceoENO);
                }
            }
            int zoptima = 0;
            if (zVogel<zENO)
            {
                zoptima = zVogel;
                lbl_ZOptimo.Text = $"Z = {zoptima}";
                lblMetodo.Text = "Vogel";
            }
            else
            {
                zoptima = zENO;
                lbl_ZOptimo.Text = $"Z = {zoptima}";
                lblMetodo.Text = "ENO";
            }
            

        }

    }
}
