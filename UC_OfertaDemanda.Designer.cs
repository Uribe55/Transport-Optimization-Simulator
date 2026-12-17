namespace WindowsFormsApp1
{
    partial class UC_OfertaDemanda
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
            this.Lbl_Ofertante = new MaterialSkin.Controls.MaterialLabel();
            this.Txt_NombreSucursalOf = new MaterialSkin.Controls.MaterialTextBox2();
            this.Cbo_Ofertante = new MaterialSkin.Controls.MaterialComboBox();
            this.Pic_Ofertante = new System.Windows.Forms.PictureBox();
            this.Btn_RegistrarOferta = new MaterialSkin.Controls.MaterialButton();
            this.Pic_Demandante = new System.Windows.Forms.PictureBox();
            this.Btn_RegistrarDemanda = new MaterialSkin.Controls.MaterialButton();
            this.Cbo_Demandante = new MaterialSkin.Controls.MaterialComboBox();
            this.Txt_NombreSucursalDem = new MaterialSkin.Controls.MaterialTextBox2();
            this.Lbl_Demandante = new MaterialSkin.Controls.MaterialLabel();
            this.txtUbicacionOf = new MaterialSkin.Controls.MaterialTextBox2();
            this.txtUbicacionDem = new MaterialSkin.Controls.MaterialTextBox2();
            ((System.ComponentModel.ISupportInitialize)(this.Pic_Ofertante)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.Pic_Demandante)).BeginInit();
            this.SuspendLayout();
            // 
            // Lbl_Ofertante
            // 
            this.Lbl_Ofertante.AutoSize = true;
            this.Lbl_Ofertante.Depth = 0;
            this.Lbl_Ofertante.Font = new System.Drawing.Font("Roboto", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.Lbl_Ofertante.FontType = MaterialSkin.MaterialSkinManager.fontType.H3;
            this.Lbl_Ofertante.Location = new System.Drawing.Point(345, 58);
            this.Lbl_Ofertante.MouseState = MaterialSkin.MouseState.HOVER;
            this.Lbl_Ofertante.Name = "Lbl_Ofertante";
            this.Lbl_Ofertante.Size = new System.Drawing.Size(201, 58);
            this.Lbl_Ofertante.TabIndex = 10;
            this.Lbl_Ofertante.Text = "Ofertante";
            // 
            // Txt_NombreSucursalOf
            // 
            this.Txt_NombreSucursalOf.AnimateReadOnly = false;
            this.Txt_NombreSucursalOf.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.Txt_NombreSucursalOf.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.Txt_NombreSucursalOf.Depth = 0;
            this.Txt_NombreSucursalOf.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.Txt_NombreSucursalOf.HideSelection = true;
            this.Txt_NombreSucursalOf.Hint = "Sucursal";
            this.Txt_NombreSucursalOf.LeadingIcon = null;
            this.Txt_NombreSucursalOf.Location = new System.Drawing.Point(190, 128);
            this.Txt_NombreSucursalOf.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Txt_NombreSucursalOf.MaxLength = 32767;
            this.Txt_NombreSucursalOf.MouseState = MaterialSkin.MouseState.OUT;
            this.Txt_NombreSucursalOf.Name = "Txt_NombreSucursalOf";
            this.Txt_NombreSucursalOf.PasswordChar = '\0';
            this.Txt_NombreSucursalOf.PrefixSuffixText = null;
            this.Txt_NombreSucursalOf.ReadOnly = false;
            this.Txt_NombreSucursalOf.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Txt_NombreSucursalOf.SelectedText = "";
            this.Txt_NombreSucursalOf.SelectionLength = 0;
            this.Txt_NombreSucursalOf.SelectionStart = 0;
            this.Txt_NombreSucursalOf.ShortcutsEnabled = true;
            this.Txt_NombreSucursalOf.Size = new System.Drawing.Size(282, 48);
            this.Txt_NombreSucursalOf.TabIndex = 11;
            this.Txt_NombreSucursalOf.TabStop = false;
            this.Txt_NombreSucursalOf.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.Txt_NombreSucursalOf.TrailingIcon = null;
            this.Txt_NombreSucursalOf.UseSystemPasswordChar = false;
            // 
            // Cbo_Ofertante
            // 
            this.Cbo_Ofertante.AutoResize = false;
            this.Cbo_Ofertante.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.Cbo_Ofertante.Depth = 0;
            this.Cbo_Ofertante.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.Cbo_Ofertante.DropDownHeight = 174;
            this.Cbo_Ofertante.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.Cbo_Ofertante.DropDownWidth = 121;
            this.Cbo_Ofertante.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.Cbo_Ofertante.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.Cbo_Ofertante.FormattingEnabled = true;
            this.Cbo_Ofertante.IntegralHeight = false;
            this.Cbo_Ofertante.ItemHeight = 43;
            this.Cbo_Ofertante.Items.AddRange(new object[] {
            "Cochabamba",
            "La Paz",
            "Tarija"});
            this.Cbo_Ofertante.Location = new System.Drawing.Point(190, 243);
            this.Cbo_Ofertante.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Cbo_Ofertante.MaxDropDownItems = 4;
            this.Cbo_Ofertante.MouseState = MaterialSkin.MouseState.OUT;
            this.Cbo_Ofertante.Name = "Cbo_Ofertante";
            this.Cbo_Ofertante.Size = new System.Drawing.Size(280, 49);
            this.Cbo_Ofertante.StartIndex = 0;
            this.Cbo_Ofertante.TabIndex = 12;
            // 
            // Pic_Ofertante
            // 
            this.Pic_Ofertante.Image = global::WindowsFormsApp1.Properties.Resources._8f9749c6_eb59_46d8_9892_c2e72098e086;
            this.Pic_Ofertante.Location = new System.Drawing.Point(514, 138);
            this.Pic_Ofertante.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Pic_Ofertante.Name = "Pic_Ofertante";
            this.Pic_Ofertante.Size = new System.Drawing.Size(201, 225);
            this.Pic_Ofertante.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.Pic_Ofertante.TabIndex = 14;
            this.Pic_Ofertante.TabStop = false;
            // 
            // Btn_RegistrarOferta
            // 
            this.Btn_RegistrarOferta.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.Btn_RegistrarOferta.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.Btn_RegistrarOferta.Depth = 0;
            this.Btn_RegistrarOferta.HighEmphasis = true;
            this.Btn_RegistrarOferta.Icon = global::WindowsFormsApp1.Properties.Resources.icons8_plus_32;
            this.Btn_RegistrarOferta.Location = new System.Drawing.Point(190, 315);
            this.Btn_RegistrarOferta.Margin = new System.Windows.Forms.Padding(4, 8, 4, 8);
            this.Btn_RegistrarOferta.MouseState = MaterialSkin.MouseState.HOVER;
            this.Btn_RegistrarOferta.Name = "Btn_RegistrarOferta";
            this.Btn_RegistrarOferta.NoAccentTextColor = System.Drawing.Color.Empty;
            this.Btn_RegistrarOferta.Size = new System.Drawing.Size(127, 36);
            this.Btn_RegistrarOferta.TabIndex = 13;
            this.Btn_RegistrarOferta.Text = "Registrar";
            this.Btn_RegistrarOferta.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.Btn_RegistrarOferta.UseAccentColor = false;
            this.Btn_RegistrarOferta.UseVisualStyleBackColor = true;
            this.Btn_RegistrarOferta.Click += new System.EventHandler(this.Btn_RegistrarOferta_Click);
            // 
            // Pic_Demandante
            // 
            this.Pic_Demandante.Image = global::WindowsFormsApp1.Properties.Resources._8f9749c6_eb59_46d8_9892_c2e72098e086;
            this.Pic_Demandante.Location = new System.Drawing.Point(190, 460);
            this.Pic_Demandante.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Pic_Demandante.Name = "Pic_Demandante";
            this.Pic_Demandante.Size = new System.Drawing.Size(201, 225);
            this.Pic_Demandante.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.Pic_Demandante.TabIndex = 19;
            this.Pic_Demandante.TabStop = false;
            // 
            // Btn_RegistrarDemanda
            // 
            this.Btn_RegistrarDemanda.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.Btn_RegistrarDemanda.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.Btn_RegistrarDemanda.Depth = 0;
            this.Btn_RegistrarDemanda.HighEmphasis = true;
            this.Btn_RegistrarDemanda.Icon = global::WindowsFormsApp1.Properties.Resources.icons8_plus_32;
            this.Btn_RegistrarDemanda.Location = new System.Drawing.Point(555, 640);
            this.Btn_RegistrarDemanda.Margin = new System.Windows.Forms.Padding(4, 8, 4, 8);
            this.Btn_RegistrarDemanda.MouseState = MaterialSkin.MouseState.HOVER;
            this.Btn_RegistrarDemanda.Name = "Btn_RegistrarDemanda";
            this.Btn_RegistrarDemanda.NoAccentTextColor = System.Drawing.Color.Empty;
            this.Btn_RegistrarDemanda.Size = new System.Drawing.Size(127, 36);
            this.Btn_RegistrarDemanda.TabIndex = 18;
            this.Btn_RegistrarDemanda.Text = "Registrar";
            this.Btn_RegistrarDemanda.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.Btn_RegistrarDemanda.UseAccentColor = false;
            this.Btn_RegistrarDemanda.UseVisualStyleBackColor = true;
            this.Btn_RegistrarDemanda.Click += new System.EventHandler(this.Btn_RegistrarDemanda_Click);
            // 
            // Cbo_Demandante
            // 
            this.Cbo_Demandante.AutoResize = false;
            this.Cbo_Demandante.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.Cbo_Demandante.Depth = 0;
            this.Cbo_Demandante.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.Cbo_Demandante.DropDownHeight = 174;
            this.Cbo_Demandante.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.Cbo_Demandante.DropDownWidth = 121;
            this.Cbo_Demandante.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.Cbo_Demandante.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.Cbo_Demandante.FormattingEnabled = true;
            this.Cbo_Demandante.IntegralHeight = false;
            this.Cbo_Demandante.ItemHeight = 43;
            this.Cbo_Demandante.Items.AddRange(new object[] {
            "Santa Cruz",
            "Sucre",
            "Oruro"});
            this.Cbo_Demandante.Location = new System.Drawing.Point(419, 570);
            this.Cbo_Demandante.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Cbo_Demandante.MaxDropDownItems = 4;
            this.Cbo_Demandante.MouseState = MaterialSkin.MouseState.OUT;
            this.Cbo_Demandante.Name = "Cbo_Demandante";
            this.Cbo_Demandante.Size = new System.Drawing.Size(280, 49);
            this.Cbo_Demandante.StartIndex = 0;
            this.Cbo_Demandante.TabIndex = 17;
            // 
            // Txt_NombreSucursalDem
            // 
            this.Txt_NombreSucursalDem.AnimateReadOnly = false;
            this.Txt_NombreSucursalDem.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.Txt_NombreSucursalDem.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.Txt_NombreSucursalDem.Depth = 0;
            this.Txt_NombreSucursalDem.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.Txt_NombreSucursalDem.HideSelection = true;
            this.Txt_NombreSucursalDem.Hint = "Sucursal";
            this.Txt_NombreSucursalDem.LeadingIcon = null;
            this.Txt_NombreSucursalDem.Location = new System.Drawing.Point(417, 460);
            this.Txt_NombreSucursalDem.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Txt_NombreSucursalDem.MaxLength = 32767;
            this.Txt_NombreSucursalDem.MouseState = MaterialSkin.MouseState.OUT;
            this.Txt_NombreSucursalDem.Name = "Txt_NombreSucursalDem";
            this.Txt_NombreSucursalDem.PasswordChar = '\0';
            this.Txt_NombreSucursalDem.PrefixSuffixText = null;
            this.Txt_NombreSucursalDem.ReadOnly = false;
            this.Txt_NombreSucursalDem.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Txt_NombreSucursalDem.SelectedText = "";
            this.Txt_NombreSucursalDem.SelectionLength = 0;
            this.Txt_NombreSucursalDem.SelectionStart = 0;
            this.Txt_NombreSucursalDem.ShortcutsEnabled = true;
            this.Txt_NombreSucursalDem.Size = new System.Drawing.Size(282, 48);
            this.Txt_NombreSucursalDem.TabIndex = 16;
            this.Txt_NombreSucursalDem.TabStop = false;
            this.Txt_NombreSucursalDem.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.Txt_NombreSucursalDem.TrailingIcon = null;
            this.Txt_NombreSucursalDem.UseSystemPasswordChar = false;
            // 
            // Lbl_Demandante
            // 
            this.Lbl_Demandante.AutoSize = true;
            this.Lbl_Demandante.Depth = 0;
            this.Lbl_Demandante.Font = new System.Drawing.Font("Roboto", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.Lbl_Demandante.FontType = MaterialSkin.MaterialSkinManager.fontType.H3;
            this.Lbl_Demandante.Location = new System.Drawing.Point(314, 379);
            this.Lbl_Demandante.MouseState = MaterialSkin.MouseState.HOVER;
            this.Lbl_Demandante.Name = "Lbl_Demandante";
            this.Lbl_Demandante.Size = new System.Drawing.Size(271, 58);
            this.Lbl_Demandante.TabIndex = 15;
            this.Lbl_Demandante.Text = "Demandante";
            // 
            // txtUbicacionOf
            // 
            this.txtUbicacionOf.AnimateReadOnly = false;
            this.txtUbicacionOf.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.txtUbicacionOf.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.txtUbicacionOf.Depth = 0;
            this.txtUbicacionOf.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtUbicacionOf.HideSelection = true;
            this.txtUbicacionOf.Hint = "Ubicacion";
            this.txtUbicacionOf.LeadingIcon = null;
            this.txtUbicacionOf.Location = new System.Drawing.Point(188, 180);
            this.txtUbicacionOf.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtUbicacionOf.MaxLength = 32767;
            this.txtUbicacionOf.MouseState = MaterialSkin.MouseState.OUT;
            this.txtUbicacionOf.Name = "txtUbicacionOf";
            this.txtUbicacionOf.PasswordChar = '\0';
            this.txtUbicacionOf.PrefixSuffixText = null;
            this.txtUbicacionOf.ReadOnly = false;
            this.txtUbicacionOf.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtUbicacionOf.SelectedText = "";
            this.txtUbicacionOf.SelectionLength = 0;
            this.txtUbicacionOf.SelectionStart = 0;
            this.txtUbicacionOf.ShortcutsEnabled = true;
            this.txtUbicacionOf.Size = new System.Drawing.Size(282, 48);
            this.txtUbicacionOf.TabIndex = 20;
            this.txtUbicacionOf.TabStop = false;
            this.txtUbicacionOf.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtUbicacionOf.TrailingIcon = null;
            this.txtUbicacionOf.UseSystemPasswordChar = false;
            // 
            // txtUbicacionDem
            // 
            this.txtUbicacionDem.AnimateReadOnly = false;
            this.txtUbicacionDem.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.txtUbicacionDem.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.txtUbicacionDem.Depth = 0;
            this.txtUbicacionDem.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.txtUbicacionDem.HideSelection = true;
            this.txtUbicacionDem.Hint = "Ubicacion";
            this.txtUbicacionDem.LeadingIcon = null;
            this.txtUbicacionDem.Location = new System.Drawing.Point(417, 512);
            this.txtUbicacionDem.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtUbicacionDem.MaxLength = 32767;
            this.txtUbicacionDem.MouseState = MaterialSkin.MouseState.OUT;
            this.txtUbicacionDem.Name = "txtUbicacionDem";
            this.txtUbicacionDem.PasswordChar = '\0';
            this.txtUbicacionDem.PrefixSuffixText = null;
            this.txtUbicacionDem.ReadOnly = false;
            this.txtUbicacionDem.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.txtUbicacionDem.SelectedText = "";
            this.txtUbicacionDem.SelectionLength = 0;
            this.txtUbicacionDem.SelectionStart = 0;
            this.txtUbicacionDem.ShortcutsEnabled = true;
            this.txtUbicacionDem.Size = new System.Drawing.Size(282, 48);
            this.txtUbicacionDem.TabIndex = 21;
            this.txtUbicacionDem.TabStop = false;
            this.txtUbicacionDem.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.txtUbicacionDem.TrailingIcon = null;
            this.txtUbicacionDem.UseSystemPasswordChar = false;
            this.txtUbicacionDem.Click += new System.EventHandler(this.txtUbicacionDem_Click);
            // 
            // UC_OfertaDemanda
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.txtUbicacionDem);
            this.Controls.Add(this.txtUbicacionOf);
            this.Controls.Add(this.Pic_Demandante);
            this.Controls.Add(this.Btn_RegistrarDemanda);
            this.Controls.Add(this.Cbo_Demandante);
            this.Controls.Add(this.Txt_NombreSucursalDem);
            this.Controls.Add(this.Lbl_Demandante);
            this.Controls.Add(this.Pic_Ofertante);
            this.Controls.Add(this.Btn_RegistrarOferta);
            this.Controls.Add(this.Cbo_Ofertante);
            this.Controls.Add(this.Txt_NombreSucursalOf);
            this.Controls.Add(this.Lbl_Ofertante);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "UC_OfertaDemanda";
            this.Size = new System.Drawing.Size(900, 722);
            this.Load += new System.EventHandler(this.UC_OfertaDemanda_Load);
            ((System.ComponentModel.ISupportInitialize)(this.Pic_Ofertante)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.Pic_Demandante)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private MaterialSkin.Controls.MaterialLabel Lbl_Ofertante;
        private MaterialSkin.Controls.MaterialTextBox2 Txt_NombreSucursalOf;
        private MaterialSkin.Controls.MaterialComboBox Cbo_Ofertante;
        private MaterialSkin.Controls.MaterialButton Btn_RegistrarOferta;
        private System.Windows.Forms.PictureBox Pic_Ofertante;
        private System.Windows.Forms.PictureBox Pic_Demandante;
        private MaterialSkin.Controls.MaterialButton Btn_RegistrarDemanda;
        private MaterialSkin.Controls.MaterialComboBox Cbo_Demandante;
        private MaterialSkin.Controls.MaterialTextBox2 Txt_NombreSucursalDem;
        private MaterialSkin.Controls.MaterialLabel Lbl_Demandante;
        private MaterialSkin.Controls.MaterialTextBox2 txtUbicacionOf;
        private MaterialSkin.Controls.MaterialTextBox2 txtUbicacionDem;
    }
}
