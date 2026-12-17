using Metodos_de_Transportes;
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

namespace WindowsFormsApp1
{
    public partial class UC_MatrizCij : UserControl
    {
        bool CijListo;
        public UC_MatrizCij()
        {
            InitializeComponent();

            iniciarListView();
            if (DatosGlobales.MatrizCostos == null)
                DatosGlobales.MatrizCostos = new Lista();

            DatosGlobales.MatrizCostos.Inicializar();

            CijListo = false;
        }
        public bool GetCijListo()
        {
            return CijListo;
        }
        private void iniciarListView()
        {
            Lsv_Matriz.Columns.Add("Ofertante/Demandante", 200);
            Lsv_Matriz.Columns.Add("Demandante 1", 150);
            Lsv_Matriz.Columns.Add("Demandante 2", 150);
            Lsv_Matriz.Columns.Add("Demandante 3", 150);

            for (int i = 1; i <= 3; i++)
            {
                ListViewItem item = new ListViewItem();
                item.Text = "Ofertante " + i; 
                item.SubItems.Add("-");
                item.SubItems.Add("-"); 
                item.SubItems.Add("-"); 

                Lsv_Matriz.Items.Add(item);
            }
        }

        private void Lsv_Matriz_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(Lsv_Matriz.SelectedItems.Count > 0)
            {
                int selectedIndex = Lsv_Matriz.SelectedItems[0].Index;

                switch (selectedIndex)
                {
                    case 0:
                        Txt_Cij1.Hint = "C11";
                        Txt_Cij2.Hint = "C12";
                        Txt_Cij3.Hint = "C13";
                        break;
                    case 1:
                        Txt_Cij1.Hint = "C21";
                        Txt_Cij2.Hint = "C22";
                        Txt_Cij3.Hint = "C23";
                        break;
                    case 2:
                        Txt_Cij1.Hint = "C31";
                        Txt_Cij2.Hint = "C32";
                        Txt_Cij3.Hint = "C33";
                        break;
                    default:
                        Txt_Cij1.Hint = "Cij";
                        break;
                }
            }
        }

        private void Btn_AdicionarCij_Click(object sender, EventArgs e)
        {
            try 
            {
                if (string.IsNullOrEmpty(Txt_Cij1.Text))
                {
                    throw new Exception("Todos los campos Cij deben estar llenos");
                }
                if (string.IsNullOrEmpty(Txt_Cij2.Text))
                {
                    throw new Exception("Todos los campos Cij deben estar llenos");
                }
                if (string.IsNullOrEmpty(Txt_Cij3.Text))
                {
                    throw new Exception("Todos los campos Cij deben estar llenos");
                }

                if (Lsv_Matriz.SelectedItems.Count > 0)
                {
                    int selectedIndex = Lsv_Matriz.SelectedItems[0].Index;

                    ListViewItem selectedItem = Lsv_Matriz.Items[selectedIndex];
                    string textoOriginal = selectedItem.Text;
                    selectedItem.SubItems.Clear(); 
                    selectedItem.Text = textoOriginal;

                    selectedItem.SubItems.Add(Txt_Cij1.Text);
                    selectedItem.SubItems.Add(Txt_Cij2.Text);
                    selectedItem.SubItems.Add(Txt_Cij3.Text);
                }

                Txt_Cij1.Clear();
                Txt_Cij2.Clear();
                Txt_Cij3.Clear();
                Txt_Cij1.Focus();

               

                if (TodasLasFilasCompletas())
                {
                    if (DatosGlobales.MatrizCostos == null)
                        DatosGlobales.MatrizCostos = new Lista();

                    CijListo = true;
                    LlenarMatrizDesdeListView(DatosGlobales.MatrizCostos);
                }


            }
            catch (Exception ex)
            {
                MessageBox.Show("Error" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private bool TodasLasFilasCompletas()
        {
            for (int i = 0; i < 3; i++)
            {
                ListViewItem item = Lsv_Matriz.Items[i];

                for (int j = 1; j <= 3; j++)
                {
                    if (item.SubItems[j].Text == "-" || item.SubItems[j].Text.Trim() == "")
                        return false;
                }
            }
            return true;
        }

        private void Txt_Cij1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                Txt_Cij2.Focus();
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
        }

        private void Txt_Cij2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                Txt_Cij3.Focus();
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
        }
        private void LlenarMatrizDesdeListView(Lista lista)
        {
            for (int fila = 0; fila < 3; fila++)
            {
                ListViewItem item = Lsv_Matriz.Items[fila];
                for (int col = 1; col <= 3; col++)
                {
                    if (item.SubItems[col].Text != "-")
                    {
                        int valor = int.Parse(item.SubItems[col].Text);
                        lista.Insertar(fila, col - 1, valor);  
                    }
                }
            }
        }

        private void Txt_Cij3_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                Btn_AdicionarCij.Focus();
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
        }


    }
}
