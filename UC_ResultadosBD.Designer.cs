namespace WindowsFormsApp1
{
    partial class UC_ResultadosBD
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
            this.Btn_Reporte = new MaterialSkin.Controls.MaterialButton();
            this.Btn_Buscar = new MaterialSkin.Controls.MaterialButton();
            this.Btn_Volver = new MaterialSkin.Controls.MaterialButton();
            this.Btn_Limpiar = new MaterialSkin.Controls.MaterialButton();
            this.materialTextBox21 = new MaterialSkin.Controls.MaterialTextBox2();
            this.materialDivider2 = new MaterialSkin.Controls.MaterialDivider();
            this.materialDivider1 = new MaterialSkin.Controls.MaterialDivider();
            this.Lsv_BaseDatos = new MaterialSkin.Controls.MaterialListView();
            this.Lbl_Nombre = new MaterialSkin.Controls.MaterialLabel();
            this.SuspendLayout();
            // 
            // Btn_Reporte
            // 
            this.Btn_Reporte.AutoSize = false;
            this.Btn_Reporte.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.Btn_Reporte.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.Btn_Reporte.Depth = 0;
            this.Btn_Reporte.HighEmphasis = true;
            this.Btn_Reporte.Icon = global::WindowsFormsApp1.Properties.Resources.icons8_report_32;
            this.Btn_Reporte.Location = new System.Drawing.Point(703, 140);
            this.Btn_Reporte.Margin = new System.Windows.Forms.Padding(4, 8, 4, 8);
            this.Btn_Reporte.MouseState = MaterialSkin.MouseState.HOVER;
            this.Btn_Reporte.Name = "Btn_Reporte";
            this.Btn_Reporte.NoAccentTextColor = System.Drawing.Color.Empty;
            this.Btn_Reporte.Size = new System.Drawing.Size(179, 45);
            this.Btn_Reporte.TabIndex = 97;
            this.Btn_Reporte.Text = "Reporte";
            this.Btn_Reporte.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.Btn_Reporte.UseAccentColor = false;
            this.Btn_Reporte.UseVisualStyleBackColor = true;
            this.Btn_Reporte.Click += new System.EventHandler(this.Btn_Reporte_Click);
            // 
            // Btn_Buscar
            // 
            this.Btn_Buscar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.Btn_Buscar.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.Btn_Buscar.Depth = 0;
            this.Btn_Buscar.HighEmphasis = true;
            this.Btn_Buscar.Icon = global::WindowsFormsApp1.Properties.Resources.icons8_search_client_32;
            this.Btn_Buscar.Location = new System.Drawing.Point(382, 140);
            this.Btn_Buscar.Margin = new System.Windows.Forms.Padding(4, 8, 4, 8);
            this.Btn_Buscar.MouseState = MaterialSkin.MouseState.HOVER;
            this.Btn_Buscar.Name = "Btn_Buscar";
            this.Btn_Buscar.NoAccentTextColor = System.Drawing.Color.Empty;
            this.Btn_Buscar.Size = new System.Drawing.Size(105, 36);
            this.Btn_Buscar.TabIndex = 93;
            this.Btn_Buscar.Text = "Buscar";
            this.Btn_Buscar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.Btn_Buscar.UseAccentColor = false;
            this.Btn_Buscar.UseVisualStyleBackColor = true;
            // 
            // Btn_Volver
            // 
            this.Btn_Volver.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.Btn_Volver.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.Btn_Volver.Depth = 0;
            this.Btn_Volver.HighEmphasis = true;
            this.Btn_Volver.Icon = global::WindowsFormsApp1.Properties.Resources.icons8_back_32;
            this.Btn_Volver.Location = new System.Drawing.Point(505, 140);
            this.Btn_Volver.Margin = new System.Windows.Forms.Padding(4, 8, 4, 8);
            this.Btn_Volver.MouseState = MaterialSkin.MouseState.HOVER;
            this.Btn_Volver.Name = "Btn_Volver";
            this.Btn_Volver.NoAccentTextColor = System.Drawing.Color.Empty;
            this.Btn_Volver.Size = new System.Drawing.Size(104, 36);
            this.Btn_Volver.TabIndex = 92;
            this.Btn_Volver.Text = "Volver";
            this.Btn_Volver.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.Btn_Volver.UseAccentColor = false;
            this.Btn_Volver.UseVisualStyleBackColor = true;
            // 
            // Btn_Limpiar
            // 
            this.Btn_Limpiar.AutoSize = false;
            this.Btn_Limpiar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.Btn_Limpiar.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.Btn_Limpiar.Depth = 0;
            this.Btn_Limpiar.HighEmphasis = true;
            this.Btn_Limpiar.Icon = global::WindowsFormsApp1.Properties.Resources.icons8_clear_32;
            this.Btn_Limpiar.Location = new System.Drawing.Point(627, 140);
            this.Btn_Limpiar.Margin = new System.Windows.Forms.Padding(4, 8, 4, 8);
            this.Btn_Limpiar.MouseState = MaterialSkin.MouseState.HOVER;
            this.Btn_Limpiar.Name = "Btn_Limpiar";
            this.Btn_Limpiar.NoAccentTextColor = System.Drawing.Color.Empty;
            this.Btn_Limpiar.Size = new System.Drawing.Size(47, 45);
            this.Btn_Limpiar.TabIndex = 91;
            this.Btn_Limpiar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.Btn_Limpiar.UseAccentColor = false;
            this.Btn_Limpiar.UseVisualStyleBackColor = true;
            // 
            // materialTextBox21
            // 
            this.materialTextBox21.AnimateReadOnly = false;
            this.materialTextBox21.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.materialTextBox21.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.materialTextBox21.Depth = 0;
            this.materialTextBox21.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.materialTextBox21.HideSelection = true;
            this.materialTextBox21.Hint = "Buscar";
            this.materialTextBox21.LeadingIcon = null;
            this.materialTextBox21.Location = new System.Drawing.Point(3, 141);
            this.materialTextBox21.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.materialTextBox21.MaxLength = 32767;
            this.materialTextBox21.MouseState = MaterialSkin.MouseState.OUT;
            this.materialTextBox21.Name = "materialTextBox21";
            this.materialTextBox21.PasswordChar = '\0';
            this.materialTextBox21.PrefixSuffixText = null;
            this.materialTextBox21.ReadOnly = false;
            this.materialTextBox21.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.materialTextBox21.SelectedText = "";
            this.materialTextBox21.SelectionLength = 0;
            this.materialTextBox21.SelectionStart = 0;
            this.materialTextBox21.ShortcutsEnabled = true;
            this.materialTextBox21.Size = new System.Drawing.Size(371, 36);
            this.materialTextBox21.TabIndex = 90;
            this.materialTextBox21.TabStop = false;
            this.materialTextBox21.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.materialTextBox21.TrailingIcon = null;
            this.materialTextBox21.UseSystemPasswordChar = false;
            this.materialTextBox21.UseTallSize = false;
            // 
            // materialDivider2
            // 
            this.materialDivider2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.materialDivider2.Depth = 0;
            this.materialDivider2.Location = new System.Drawing.Point(0, 134);
            this.materialDivider2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.materialDivider2.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialDivider2.Name = "materialDivider2";
            this.materialDivider2.Size = new System.Drawing.Size(677, 55);
            this.materialDivider2.TabIndex = 89;
            this.materialDivider2.Text = "materialDivider2";
            // 
            // materialDivider1
            // 
            this.materialDivider1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.materialDivider1.Depth = 0;
            this.materialDivider1.Location = new System.Drawing.Point(684, 134);
            this.materialDivider1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.materialDivider1.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialDivider1.Name = "materialDivider1";
            this.materialDivider1.Size = new System.Drawing.Size(216, 55);
            this.materialDivider1.TabIndex = 88;
            this.materialDivider1.Text = "materialDivider1";
            // 
            // Lsv_BaseDatos
            // 
            this.Lsv_BaseDatos.AutoSizeTable = false;
            this.Lsv_BaseDatos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.Lsv_BaseDatos.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.Lsv_BaseDatos.Depth = 0;
            this.Lsv_BaseDatos.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.Lsv_BaseDatos.FullRowSelect = true;
            this.Lsv_BaseDatos.HideSelection = false;
            this.Lsv_BaseDatos.Location = new System.Drawing.Point(0, 193);
            this.Lsv_BaseDatos.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Lsv_BaseDatos.MinimumSize = new System.Drawing.Size(225, 125);
            this.Lsv_BaseDatos.MouseLocation = new System.Drawing.Point(-1, -1);
            this.Lsv_BaseDatos.MouseState = MaterialSkin.MouseState.OUT;
            this.Lsv_BaseDatos.Name = "Lsv_BaseDatos";
            this.Lsv_BaseDatos.OwnerDraw = true;
            this.Lsv_BaseDatos.Size = new System.Drawing.Size(900, 529);
            this.Lsv_BaseDatos.TabIndex = 84;
            this.Lsv_BaseDatos.UseCompatibleStateImageBehavior = false;
            this.Lsv_BaseDatos.View = System.Windows.Forms.View.Details;
            // 
            // Lbl_Nombre
            // 
            this.Lbl_Nombre.AutoSize = true;
            this.Lbl_Nombre.Depth = 0;
            this.Lbl_Nombre.Font = new System.Drawing.Font("Roboto", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.Lbl_Nombre.FontType = MaterialSkin.MaterialSkinManager.fontType.H3;
            this.Lbl_Nombre.Location = new System.Drawing.Point(300, 55);
            this.Lbl_Nombre.MouseState = MaterialSkin.MouseState.HOVER;
            this.Lbl_Nombre.Name = "Lbl_Nombre";
            this.Lbl_Nombre.Size = new System.Drawing.Size(240, 58);
            this.Lbl_Nombre.TabIndex = 83;
            this.Lbl_Nombre.Text = "Resultados";
            // 
            // UC_ResultadosBD
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.Btn_Reporte);
            this.Controls.Add(this.Btn_Buscar);
            this.Controls.Add(this.Btn_Volver);
            this.Controls.Add(this.Btn_Limpiar);
            this.Controls.Add(this.materialTextBox21);
            this.Controls.Add(this.materialDivider2);
            this.Controls.Add(this.materialDivider1);
            this.Controls.Add(this.Lsv_BaseDatos);
            this.Controls.Add(this.Lbl_Nombre);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "UC_ResultadosBD";
            this.Size = new System.Drawing.Size(900, 722);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private MaterialSkin.Controls.MaterialButton Btn_Reporte;
        private MaterialSkin.Controls.MaterialButton Btn_Buscar;
        private MaterialSkin.Controls.MaterialButton Btn_Volver;
        private MaterialSkin.Controls.MaterialButton Btn_Limpiar;
        private MaterialSkin.Controls.MaterialTextBox2 materialTextBox21;
        private MaterialSkin.Controls.MaterialDivider materialDivider2;
        private MaterialSkin.Controls.MaterialDivider materialDivider1;
        private MaterialSkin.Controls.MaterialListView Lsv_BaseDatos;
        private MaterialSkin.Controls.MaterialLabel Lbl_Nombre;
    }
}
