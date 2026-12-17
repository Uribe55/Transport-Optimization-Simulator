namespace WindowsFormsApp1
{
    partial class UC_MatrizCij
    {
        /// <summary> 
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de componentes

        /// <summary> 
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.Lbl_Nombre = new MaterialSkin.Controls.MaterialLabel();
            this.Lsv_Matriz = new MaterialSkin.Controls.MaterialListView();
            this.Btn_AdicionarCij = new MaterialSkin.Controls.MaterialButton();
            this.Txt_Cij1 = new MaterialSkin.Controls.MaterialTextBox();
            this.Txt_Cij2 = new MaterialSkin.Controls.MaterialTextBox();
            this.Txt_Cij3 = new MaterialSkin.Controls.MaterialTextBox();
            this.SuspendLayout();
            // 
            // Lbl_Nombre
            // 
            this.Lbl_Nombre.AutoSize = true;
            this.Lbl_Nombre.Depth = 0;
            this.Lbl_Nombre.Font = new System.Drawing.Font("Roboto", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.Lbl_Nombre.FontType = MaterialSkin.MaterialSkinManager.fontType.H3;
            this.Lbl_Nombre.Location = new System.Drawing.Point(298, 63);
            this.Lbl_Nombre.MouseState = MaterialSkin.MouseState.HOVER;
            this.Lbl_Nombre.Name = "Lbl_Nombre";
            this.Lbl_Nombre.Size = new System.Drawing.Size(203, 58);
            this.Lbl_Nombre.TabIndex = 10;
            this.Lbl_Nombre.Text = "Matriz Cij";
            // 
            // Lsv_Matriz
            // 
            this.Lsv_Matriz.Activation = System.Windows.Forms.ItemActivation.OneClick;
            this.Lsv_Matriz.AutoSizeTable = false;
            this.Lsv_Matriz.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.Lsv_Matriz.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.Lsv_Matriz.Depth = 0;
            this.Lsv_Matriz.Font = new System.Drawing.Font("Microsoft Sans Serif", 22.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lsv_Matriz.FullRowSelect = true;
            this.Lsv_Matriz.HideSelection = false;
            this.Lsv_Matriz.ImeMode = System.Windows.Forms.ImeMode.On;
            this.Lsv_Matriz.Location = new System.Drawing.Point(66, 143);
            this.Lsv_Matriz.MinimumSize = new System.Drawing.Size(200, 100);
            this.Lsv_Matriz.MouseLocation = new System.Drawing.Point(-1, -1);
            this.Lsv_Matriz.MouseState = MaterialSkin.MouseState.OUT;
            this.Lsv_Matriz.Name = "Lsv_Matriz";
            this.Lsv_Matriz.OwnerDraw = true;
            this.Lsv_Matriz.Size = new System.Drawing.Size(669, 248);
            this.Lsv_Matriz.TabIndex = 11;
            this.Lsv_Matriz.UseCompatibleStateImageBehavior = false;
            this.Lsv_Matriz.View = System.Windows.Forms.View.Details;
            this.Lsv_Matriz.SelectedIndexChanged += new System.EventHandler(this.Lsv_Matriz_SelectedIndexChanged);
            // 
            // Btn_AdicionarCij
            // 
            this.Btn_AdicionarCij.AutoSize = false;
            this.Btn_AdicionarCij.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.Btn_AdicionarCij.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.Btn_AdicionarCij.Depth = 0;
            this.Btn_AdicionarCij.HighEmphasis = true;
            this.Btn_AdicionarCij.Icon = null;
            this.Btn_AdicionarCij.Location = new System.Drawing.Point(66, 423);
            this.Btn_AdicionarCij.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.Btn_AdicionarCij.MouseState = MaterialSkin.MouseState.HOVER;
            this.Btn_AdicionarCij.Name = "Btn_AdicionarCij";
            this.Btn_AdicionarCij.NoAccentTextColor = System.Drawing.Color.Empty;
            this.Btn_AdicionarCij.Size = new System.Drawing.Size(135, 48);
            this.Btn_AdicionarCij.TabIndex = 15;
            this.Btn_AdicionarCij.Text = "Adicionar Cij";
            this.Btn_AdicionarCij.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.Btn_AdicionarCij.UseAccentColor = false;
            this.Btn_AdicionarCij.UseVisualStyleBackColor = true;
            this.Btn_AdicionarCij.Click += new System.EventHandler(this.Btn_AdicionarCij_Click);
            // 
            // Txt_Cij1
            // 
            this.Txt_Cij1.AnimateReadOnly = false;
            this.Txt_Cij1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.Txt_Cij1.Depth = 0;
            this.Txt_Cij1.Font = new System.Drawing.Font("Roboto", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.Txt_Cij1.LeadingIcon = null;
            this.Txt_Cij1.Location = new System.Drawing.Point(285, 423);
            this.Txt_Cij1.MaxLength = 50;
            this.Txt_Cij1.MouseState = MaterialSkin.MouseState.OUT;
            this.Txt_Cij1.Multiline = false;
            this.Txt_Cij1.Name = "Txt_Cij1";
            this.Txt_Cij1.Size = new System.Drawing.Size(89, 50);
            this.Txt_Cij1.TabIndex = 16;
            this.Txt_Cij1.Text = "";
            this.Txt_Cij1.TrailingIcon = null;
            this.Txt_Cij1.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Txt_Cij1_KeyPress);
            // 
            // Txt_Cij2
            // 
            this.Txt_Cij2.AnimateReadOnly = false;
            this.Txt_Cij2.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.Txt_Cij2.Depth = 0;
            this.Txt_Cij2.Font = new System.Drawing.Font("Roboto", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.Txt_Cij2.LeadingIcon = null;
            this.Txt_Cij2.Location = new System.Drawing.Point(431, 421);
            this.Txt_Cij2.MaxLength = 50;
            this.Txt_Cij2.MouseState = MaterialSkin.MouseState.OUT;
            this.Txt_Cij2.Multiline = false;
            this.Txt_Cij2.Name = "Txt_Cij2";
            this.Txt_Cij2.Size = new System.Drawing.Size(89, 50);
            this.Txt_Cij2.TabIndex = 17;
            this.Txt_Cij2.Text = "";
            this.Txt_Cij2.TrailingIcon = null;
            this.Txt_Cij2.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Txt_Cij2_KeyPress);
            // 
            // Txt_Cij3
            // 
            this.Txt_Cij3.AnimateReadOnly = false;
            this.Txt_Cij3.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.Txt_Cij3.Depth = 0;
            this.Txt_Cij3.Font = new System.Drawing.Font("Roboto", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.Txt_Cij3.LeadingIcon = null;
            this.Txt_Cij3.Location = new System.Drawing.Point(580, 422);
            this.Txt_Cij3.MaxLength = 50;
            this.Txt_Cij3.MouseState = MaterialSkin.MouseState.OUT;
            this.Txt_Cij3.Multiline = false;
            this.Txt_Cij3.Name = "Txt_Cij3";
            this.Txt_Cij3.Size = new System.Drawing.Size(89, 50);
            this.Txt_Cij3.TabIndex = 18;
            this.Txt_Cij3.Text = "";
            this.Txt_Cij3.TrailingIcon = null;
            this.Txt_Cij3.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Txt_Cij3_KeyPress);
            // 
            // UC_MatrizCij
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.Txt_Cij3);
            this.Controls.Add(this.Txt_Cij2);
            this.Controls.Add(this.Txt_Cij1);
            this.Controls.Add(this.Btn_AdicionarCij);
            this.Controls.Add(this.Lsv_Matriz);
            this.Controls.Add(this.Lbl_Nombre);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(5);
            this.Name = "UC_MatrizCij";
            this.Size = new System.Drawing.Size(831, 579);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private MaterialSkin.Controls.MaterialLabel Lbl_Nombre;
        private MaterialSkin.Controls.MaterialListView Lsv_Matriz;
        private MaterialSkin.Controls.MaterialButton Btn_AdicionarCij;
        private MaterialSkin.Controls.MaterialTextBox Txt_Cij1;
        private MaterialSkin.Controls.MaterialTextBox Txt_Cij2;
        private MaterialSkin.Controls.MaterialTextBox Txt_Cij3;
    }
}
