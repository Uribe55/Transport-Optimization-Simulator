using MaterialSkin;
using MaterialSkin.Controls;
using Metodos_de_Transportes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Fmr_Comparar : MaterialForm
    {
        private Cola anterioresOfertas;
        private Cola actualesOfertas;
        private Cola anterioresDemandas;
        private Cola actualesDemandas;
        public Fmr_Comparar(Cola antOfer, Cola actOfer, Cola antDem, Cola actDem)
        {
            InitializeComponent();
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
            anterioresOfertas = antOfer;
            actualesOfertas = actOfer;
            anterioresDemandas = antDem;
            actualesDemandas = actDem;
            MostrarEnListBox();
        }
        private void MostrarEnListBox()
        {
            Lst_Anterior.Items.Clear();
            Lst_Actual.Items.Clear();
            Lst_Anterior.AddItem("OFERTAS ANTERIORES:");
            MostrarCola("y", anterioresOfertas, Lst_Anterior);
            Lst_Anterior.AddItem("");

            Lst_Actual.AddItem("OFERTAS ACTUALES:");
            MostrarCola("y", actualesOfertas, Lst_Actual);
            Lst_Actual.AddItem("");
            Lst_Anterior.AddItem("DEMANDAS ANTERIORES:");
            MostrarCola("y", anterioresDemandas, Lst_Anterior);
            Lst_Anterior.AddItem("");

            Lst_Actual.AddItem("DEMANDAS ACTUALES:");
            MostrarCola("y", actualesDemandas, Lst_Actual);
            Lst_Actual.AddItem("");
        }
        private void MostrarCola(string prefijo, Cola cola, MaterialListBox lista)
        {
            if (cola == null)
            {
                lista.AddItem(" --- SIN DATOS --- ");
                return;
            }

            int index = 1;
            NodoRungeKutta nodo = cola.Dev_FrenteRungeKutta();

            while (nodo != null)
            {
                lista.AddItem($"{prefijo} ({index}): {nodo.Num}");
                index++;
                nodo = nodo.Direccion;
            }
        }
        private void Fmr_Comparar_Load(object sender, EventArgs e)
        {
        }
    }
}
