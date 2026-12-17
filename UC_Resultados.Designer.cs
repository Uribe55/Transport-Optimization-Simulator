namespace WindowsFormsApp1
{
    partial class UC_Resultados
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
            this.Lst_Vogel = new MaterialSkin.Controls.MaterialListBox();
            this.Lbl_Vogel = new MaterialSkin.Controls.MaterialLabel();
            this.Lbl_ENO = new MaterialSkin.Controls.MaterialLabel();
            this.Lst_ENO = new MaterialSkin.Controls.MaterialListBox();
            this.Lbl_Comparar = new MaterialSkin.Controls.MaterialButton();
            this.Lbl_ResulatadoOptimo = new MaterialSkin.Controls.MaterialLabel();
            this.lbl_ZOptimo = new MaterialSkin.Controls.MaterialTextBox2();
            this.lblMetodo = new MaterialSkin.Controls.MaterialLabel();
            this.lblBalanceo = new MaterialSkin.Controls.MaterialLabel();
            this.lblBalanceoENO = new MaterialSkin.Controls.MaterialLabel();
            this.SuspendLayout();
            // 
            // Lbl_Nombre
            // 
            this.Lbl_Nombre.AutoSize = true;
            this.Lbl_Nombre.Depth = 0;
            this.Lbl_Nombre.Font = new System.Drawing.Font("Roboto", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.Lbl_Nombre.FontType = MaterialSkin.MaterialSkinManager.fontType.H3;
            this.Lbl_Nombre.Location = new System.Drawing.Point(196, 48);
            this.Lbl_Nombre.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.Lbl_Nombre.MouseState = MaterialSkin.MouseState.HOVER;
            this.Lbl_Nombre.Name = "Lbl_Nombre";
            this.Lbl_Nombre.Size = new System.Drawing.Size(240, 58);
            this.Lbl_Nombre.TabIndex = 9;
            this.Lbl_Nombre.Text = "Resultados";
            // 
            // Lst_Vogel
            // 
            this.Lst_Vogel.BackColor = System.Drawing.Color.White;
            this.Lst_Vogel.BorderColor = System.Drawing.Color.LightGray;
            this.Lst_Vogel.Depth = 0;
            this.Lst_Vogel.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.Lst_Vogel.Location = new System.Drawing.Point(11, 135);
            this.Lst_Vogel.Margin = new System.Windows.Forms.Padding(2);
            this.Lst_Vogel.MouseState = MaterialSkin.MouseState.HOVER;
            this.Lst_Vogel.Name = "Lst_Vogel";
            this.Lst_Vogel.SelectedIndex = -1;
            this.Lst_Vogel.SelectedItem = null;
            this.Lst_Vogel.Size = new System.Drawing.Size(210, 232);
            this.Lst_Vogel.TabIndex = 10;
            // 
            // Lbl_Vogel
            // 
            this.Lbl_Vogel.AutoSize = true;
            this.Lbl_Vogel.Depth = 0;
            this.Lbl_Vogel.Font = new System.Drawing.Font("Roboto", 34F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.Lbl_Vogel.FontType = MaterialSkin.MaterialSkinManager.fontType.H4;
            this.Lbl_Vogel.Location = new System.Drawing.Point(94, 96);
            this.Lbl_Vogel.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.Lbl_Vogel.MouseState = MaterialSkin.MouseState.HOVER;
            this.Lbl_Vogel.Name = "Lbl_Vogel";
            this.Lbl_Vogel.Size = new System.Drawing.Size(87, 41);
            this.Lbl_Vogel.TabIndex = 11;
            this.Lbl_Vogel.Text = "Vogel";
            // 
            // Lbl_ENO
            // 
            this.Lbl_ENO.AutoSize = true;
            this.Lbl_ENO.Depth = 0;
            this.Lbl_ENO.Font = new System.Drawing.Font("Roboto", 34F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.Lbl_ENO.FontType = MaterialSkin.MaterialSkinManager.fontType.H4;
            this.Lbl_ENO.Location = new System.Drawing.Point(440, 96);
            this.Lbl_ENO.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.Lbl_ENO.MouseState = MaterialSkin.MouseState.HOVER;
            this.Lbl_ENO.Name = "Lbl_ENO";
            this.Lbl_ENO.Size = new System.Drawing.Size(94, 41);
            this.Lbl_ENO.TabIndex = 13;
            this.Lbl_ENO.Text = "E.N.O.";
            // 
            // Lst_ENO
            // 
            this.Lst_ENO.BackColor = System.Drawing.Color.White;
            this.Lst_ENO.BorderColor = System.Drawing.Color.LightGray;
            this.Lst_ENO.Depth = 0;
            this.Lst_ENO.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.Lst_ENO.Location = new System.Drawing.Point(400, 135);
            this.Lst_ENO.Margin = new System.Windows.Forms.Padding(2);
            this.Lst_ENO.MouseState = MaterialSkin.MouseState.HOVER;
            this.Lst_ENO.Name = "Lst_ENO";
            this.Lst_ENO.SelectedIndex = -1;
            this.Lst_ENO.SelectedItem = null;
            this.Lst_ENO.Size = new System.Drawing.Size(205, 232);
            this.Lst_ENO.TabIndex = 12;
            // 
            // Lbl_Comparar
            // 
            this.Lbl_Comparar.AutoSize = false;
            this.Lbl_Comparar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.Lbl_Comparar.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.Lbl_Comparar.Depth = 0;
            this.Lbl_Comparar.HighEmphasis = true;
            this.Lbl_Comparar.Icon = global::WindowsFormsApp1.Properties.Resources.icons8_compare_32;
            this.Lbl_Comparar.Location = new System.Drawing.Point(249, 195);
            this.Lbl_Comparar.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.Lbl_Comparar.MouseState = MaterialSkin.MouseState.HOVER;
            this.Lbl_Comparar.Name = "Lbl_Comparar";
            this.Lbl_Comparar.NoAccentTextColor = System.Drawing.Color.Empty;
            this.Lbl_Comparar.Size = new System.Drawing.Size(118, 46);
            this.Lbl_Comparar.TabIndex = 15;
            this.Lbl_Comparar.Text = "Comparar";
            this.Lbl_Comparar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.Lbl_Comparar.UseAccentColor = false;
            this.Lbl_Comparar.UseVisualStyleBackColor = true;
            this.Lbl_Comparar.Click += new System.EventHandler(this.Lbl_Comparar_Click);
            // 
            // Lbl_ResulatadoOptimo
            // 
            this.Lbl_ResulatadoOptimo.AutoSize = true;
            this.Lbl_ResulatadoOptimo.Depth = 0;
            this.Lbl_ResulatadoOptimo.Font = new System.Drawing.Font("Roboto Medium", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.Lbl_ResulatadoOptimo.FontType = MaterialSkin.MaterialSkinManager.fontType.H6;
            this.Lbl_ResulatadoOptimo.Location = new System.Drawing.Point(225, 264);
            this.Lbl_ResulatadoOptimo.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.Lbl_ResulatadoOptimo.MouseState = MaterialSkin.MouseState.HOVER;
            this.Lbl_ResulatadoOptimo.Name = "Lbl_ResulatadoOptimo";
            this.Lbl_ResulatadoOptimo.Size = new System.Drawing.Size(160, 24);
            this.Lbl_ResulatadoOptimo.TabIndex = 16;
            this.Lbl_ResulatadoOptimo.Text = "Resultado Optimo";
            // 
            // lbl_ZOptimo
            // 
            this.lbl_ZOptimo.AnimateReadOnly = false;
            this.lbl_ZOptimo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.lbl_ZOptimo.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.lbl_ZOptimo.Depth = 0;
            this.lbl_ZOptimo.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lbl_ZOptimo.HideSelection = true;
            this.lbl_ZOptimo.Hint = "Z Retrogrado";
            this.lbl_ZOptimo.LeadingIcon = null;
            this.lbl_ZOptimo.Location = new System.Drawing.Point(249, 290);
            this.lbl_ZOptimo.Margin = new System.Windows.Forms.Padding(2);
            this.lbl_ZOptimo.MaxLength = 32767;
            this.lbl_ZOptimo.MouseState = MaterialSkin.MouseState.OUT;
            this.lbl_ZOptimo.Name = "lbl_ZOptimo";
            this.lbl_ZOptimo.PasswordChar = '\0';
            this.lbl_ZOptimo.PrefixSuffixText = null;
            this.lbl_ZOptimo.ReadOnly = true;
            this.lbl_ZOptimo.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lbl_ZOptimo.SelectedText = "";
            this.lbl_ZOptimo.SelectionLength = 0;
            this.lbl_ZOptimo.SelectionStart = 0;
            this.lbl_ZOptimo.ShortcutsEnabled = true;
            this.lbl_ZOptimo.Size = new System.Drawing.Size(110, 48);
            this.lbl_ZOptimo.TabIndex = 17;
            this.lbl_ZOptimo.TabStop = false;
            this.lbl_ZOptimo.Text = "Z = xxxxxxxxx";
            this.lbl_ZOptimo.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.lbl_ZOptimo.TrailingIcon = null;
            this.lbl_ZOptimo.UseSystemPasswordChar = false;
            // 
            // lblMetodo
            // 
            this.lblMetodo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblMetodo.Depth = 0;
            this.lblMetodo.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblMetodo.Location = new System.Drawing.Point(249, 362);
            this.lblMetodo.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblMetodo.Name = "lblMetodo";
            this.lblMetodo.Size = new System.Drawing.Size(110, 33);
            this.lblMetodo.TabIndex = 19;
            // 
            // lblBalanceo
            // 
            this.lblBalanceo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblBalanceo.Depth = 0;
            this.lblBalanceo.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblBalanceo.Location = new System.Drawing.Point(24, 381);
            this.lblBalanceo.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblBalanceo.Name = "lblBalanceo";
            this.lblBalanceo.Size = new System.Drawing.Size(185, 62);
            this.lblBalanceo.TabIndex = 20;
            // 
            // lblBalanceoENO
            // 
            this.lblBalanceoENO.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblBalanceoENO.Depth = 0;
            this.lblBalanceoENO.Font = new System.Drawing.Font("Roboto", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.lblBalanceoENO.Location = new System.Drawing.Point(395, 381);
            this.lblBalanceoENO.MouseState = MaterialSkin.MouseState.HOVER;
            this.lblBalanceoENO.Name = "lblBalanceoENO";
            this.lblBalanceoENO.Size = new System.Drawing.Size(185, 62);
            this.lblBalanceoENO.TabIndex = 21;
            // 
            // UC_Resultados
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lblBalanceoENO);
            this.Controls.Add(this.lblBalanceo);
            this.Controls.Add(this.lblMetodo);
            this.Controls.Add(this.lbl_ZOptimo);
            this.Controls.Add(this.Lbl_ResulatadoOptimo);
            this.Controls.Add(this.Lbl_Comparar);
            this.Controls.Add(this.Lbl_ENO);
            this.Controls.Add(this.Lst_ENO);
            this.Controls.Add(this.Lbl_Vogel);
            this.Controls.Add(this.Lst_Vogel);
            this.Controls.Add(this.Lbl_Nombre);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "UC_Resultados";
            this.Size = new System.Drawing.Size(622, 470);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private MaterialSkin.Controls.MaterialLabel Lbl_Nombre;
        private MaterialSkin.Controls.MaterialListBox Lst_Vogel;
        private MaterialSkin.Controls.MaterialLabel Lbl_Vogel;
        private MaterialSkin.Controls.MaterialLabel Lbl_ENO;
        private MaterialSkin.Controls.MaterialListBox Lst_ENO;
        private MaterialSkin.Controls.MaterialButton Lbl_Comparar;
        private MaterialSkin.Controls.MaterialLabel Lbl_ResulatadoOptimo;
        private MaterialSkin.Controls.MaterialTextBox2 lbl_ZOptimo;
        private MaterialSkin.Controls.MaterialLabel lblMetodo;
        private MaterialSkin.Controls.MaterialLabel lblBalanceo;
        private MaterialSkin.Controls.MaterialLabel lblBalanceoENO;
    }
}
