namespace WindowsFormsApp1
{
    partial class UC_TablaDistribuidora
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
            this.Btn_Cancelar = new MaterialSkin.Controls.MaterialButton();
            this.Btn_Guardar = new MaterialSkin.Controls.MaterialButton();
            this.Btn_Eliminar = new MaterialSkin.Controls.MaterialButton();
            this.Btn_Actualizar = new MaterialSkin.Controls.MaterialButton();
            this.Btn_Nuevo = new MaterialSkin.Controls.MaterialButton();
            this.Btn_Buscar = new MaterialSkin.Controls.MaterialButton();
            this.Btn_Volver = new MaterialSkin.Controls.MaterialButton();
            this.Btn_Limpiar = new MaterialSkin.Controls.MaterialButton();
            this.Txt_Buscar = new MaterialSkin.Controls.MaterialTextBox2();
            this.materialDivider2 = new MaterialSkin.Controls.MaterialDivider();
            this.materialDivider1 = new MaterialSkin.Controls.MaterialDivider();
            this.Cbo_Origen = new MaterialSkin.Controls.MaterialComboBox();
            this.Txt_Nombre = new MaterialSkin.Controls.MaterialTextBox2();
            this.Lsv_Distribuidora = new MaterialSkin.Controls.MaterialListView();
            this.Txt_Ubicacion = new MaterialSkin.Controls.MaterialTextBox2();
            this.SuspendLayout();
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
            this.Lbl_Nombre.Size = new System.Drawing.Size(274, 58);
            this.Lbl_Nombre.TabIndex = 68;
            this.Lbl_Nombre.Text = "Distribuidora";
            // 
            // Btn_Cancelar
            // 
            this.Btn_Cancelar.AutoSize = false;
            this.Btn_Cancelar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.Btn_Cancelar.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.Btn_Cancelar.Depth = 0;
            this.Btn_Cancelar.HighEmphasis = true;
            this.Btn_Cancelar.Icon = global::WindowsFormsApp1.Properties.Resources.icons8_report_32;
            this.Btn_Cancelar.Location = new System.Drawing.Point(703, 639);
            this.Btn_Cancelar.Margin = new System.Windows.Forms.Padding(4, 8, 4, 8);
            this.Btn_Cancelar.MouseState = MaterialSkin.MouseState.HOVER;
            this.Btn_Cancelar.Name = "Btn_Cancelar";
            this.Btn_Cancelar.NoAccentTextColor = System.Drawing.Color.Empty;
            this.Btn_Cancelar.Size = new System.Drawing.Size(179, 68);
            this.Btn_Cancelar.TabIndex = 94;
            this.Btn_Cancelar.Text = "Cancelar";
            this.Btn_Cancelar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.Btn_Cancelar.UseAccentColor = false;
            this.Btn_Cancelar.UseVisualStyleBackColor = true;
            this.Btn_Cancelar.Click += new System.EventHandler(this.Btn_Cancelar_Click);
            // 
            // Btn_Guardar
            // 
            this.Btn_Guardar.AutoSize = false;
            this.Btn_Guardar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.Btn_Guardar.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.Btn_Guardar.Depth = 0;
            this.Btn_Guardar.HighEmphasis = true;
            this.Btn_Guardar.Icon = global::WindowsFormsApp1.Properties.Resources.icons8_delete_document_32;
            this.Btn_Guardar.Location = new System.Drawing.Point(703, 556);
            this.Btn_Guardar.Margin = new System.Windows.Forms.Padding(4, 8, 4, 8);
            this.Btn_Guardar.MouseState = MaterialSkin.MouseState.HOVER;
            this.Btn_Guardar.Name = "Btn_Guardar";
            this.Btn_Guardar.NoAccentTextColor = System.Drawing.Color.Empty;
            this.Btn_Guardar.Size = new System.Drawing.Size(179, 68);
            this.Btn_Guardar.TabIndex = 93;
            this.Btn_Guardar.Text = "Guardar";
            this.Btn_Guardar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.Btn_Guardar.UseAccentColor = false;
            this.Btn_Guardar.UseVisualStyleBackColor = true;
            this.Btn_Guardar.Click += new System.EventHandler(this.Btn_Guardar_Click);
            // 
            // Btn_Eliminar
            // 
            this.Btn_Eliminar.AutoSize = false;
            this.Btn_Eliminar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.Btn_Eliminar.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.Btn_Eliminar.Depth = 0;
            this.Btn_Eliminar.HighEmphasis = true;
            this.Btn_Eliminar.Icon = global::WindowsFormsApp1.Properties.Resources.icons8_delete_document_32;
            this.Btn_Eliminar.Location = new System.Drawing.Point(703, 309);
            this.Btn_Eliminar.Margin = new System.Windows.Forms.Padding(4, 8, 4, 8);
            this.Btn_Eliminar.MouseState = MaterialSkin.MouseState.HOVER;
            this.Btn_Eliminar.Name = "Btn_Eliminar";
            this.Btn_Eliminar.NoAccentTextColor = System.Drawing.Color.Empty;
            this.Btn_Eliminar.Size = new System.Drawing.Size(179, 68);
            this.Btn_Eliminar.TabIndex = 91;
            this.Btn_Eliminar.Text = "Eliminar";
            this.Btn_Eliminar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.Btn_Eliminar.UseAccentColor = false;
            this.Btn_Eliminar.UseVisualStyleBackColor = true;
            this.Btn_Eliminar.Click += new System.EventHandler(this.Btn_Eliminar_Click);
            // 
            // Btn_Actualizar
            // 
            this.Btn_Actualizar.AutoSize = false;
            this.Btn_Actualizar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.Btn_Actualizar.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.Btn_Actualizar.Depth = 0;
            this.Btn_Actualizar.HighEmphasis = true;
            this.Btn_Actualizar.Icon = global::WindowsFormsApp1.Properties.Resources.icons8_update_32;
            this.Btn_Actualizar.Location = new System.Drawing.Point(703, 226);
            this.Btn_Actualizar.Margin = new System.Windows.Forms.Padding(4, 8, 4, 8);
            this.Btn_Actualizar.MouseState = MaterialSkin.MouseState.HOVER;
            this.Btn_Actualizar.Name = "Btn_Actualizar";
            this.Btn_Actualizar.NoAccentTextColor = System.Drawing.Color.Empty;
            this.Btn_Actualizar.Size = new System.Drawing.Size(179, 68);
            this.Btn_Actualizar.TabIndex = 90;
            this.Btn_Actualizar.Text = "Actualizar";
            this.Btn_Actualizar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.Btn_Actualizar.UseAccentColor = false;
            this.Btn_Actualizar.UseVisualStyleBackColor = true;
            this.Btn_Actualizar.Click += new System.EventHandler(this.Btn_Actualizar_Click);
            // 
            // Btn_Nuevo
            // 
            this.Btn_Nuevo.AutoSize = false;
            this.Btn_Nuevo.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.Btn_Nuevo.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.Btn_Nuevo.Depth = 0;
            this.Btn_Nuevo.HighEmphasis = true;
            this.Btn_Nuevo.Icon = global::WindowsFormsApp1.Properties.Resources.icons8_plus_32;
            this.Btn_Nuevo.Location = new System.Drawing.Point(703, 144);
            this.Btn_Nuevo.Margin = new System.Windows.Forms.Padding(4, 8, 4, 8);
            this.Btn_Nuevo.MouseState = MaterialSkin.MouseState.HOVER;
            this.Btn_Nuevo.Name = "Btn_Nuevo";
            this.Btn_Nuevo.NoAccentTextColor = System.Drawing.Color.Empty;
            this.Btn_Nuevo.Size = new System.Drawing.Size(179, 68);
            this.Btn_Nuevo.TabIndex = 89;
            this.Btn_Nuevo.Text = "Nuevo";
            this.Btn_Nuevo.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.Btn_Nuevo.UseAccentColor = false;
            this.Btn_Nuevo.UseVisualStyleBackColor = true;
            this.Btn_Nuevo.Click += new System.EventHandler(this.Btn_Nuevo_Click);
            // 
            // Btn_Buscar
            // 
            this.Btn_Buscar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.Btn_Buscar.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.Btn_Buscar.Depth = 0;
            this.Btn_Buscar.HighEmphasis = true;
            this.Btn_Buscar.Icon = global::WindowsFormsApp1.Properties.Resources.icons8_search_client_32;
            this.Btn_Buscar.Location = new System.Drawing.Point(430, 325);
            this.Btn_Buscar.Margin = new System.Windows.Forms.Padding(4, 8, 4, 8);
            this.Btn_Buscar.MouseState = MaterialSkin.MouseState.HOVER;
            this.Btn_Buscar.Name = "Btn_Buscar";
            this.Btn_Buscar.NoAccentTextColor = System.Drawing.Color.Empty;
            this.Btn_Buscar.Size = new System.Drawing.Size(105, 36);
            this.Btn_Buscar.TabIndex = 88;
            this.Btn_Buscar.Text = "Buscar";
            this.Btn_Buscar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.Btn_Buscar.UseAccentColor = false;
            this.Btn_Buscar.UseVisualStyleBackColor = true;
            this.Btn_Buscar.Click += new System.EventHandler(this.Btn_Buscar_Click);
            // 
            // Btn_Volver
            // 
            this.Btn_Volver.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.Btn_Volver.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.Btn_Volver.Depth = 0;
            this.Btn_Volver.HighEmphasis = true;
            this.Btn_Volver.Icon = global::WindowsFormsApp1.Properties.Resources.icons8_back_32;
            this.Btn_Volver.Location = new System.Drawing.Point(557, 325);
            this.Btn_Volver.Margin = new System.Windows.Forms.Padding(4, 8, 4, 8);
            this.Btn_Volver.MouseState = MaterialSkin.MouseState.HOVER;
            this.Btn_Volver.Name = "Btn_Volver";
            this.Btn_Volver.NoAccentTextColor = System.Drawing.Color.Empty;
            this.Btn_Volver.Size = new System.Drawing.Size(104, 36);
            this.Btn_Volver.TabIndex = 87;
            this.Btn_Volver.Text = "Volver";
            this.Btn_Volver.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.Btn_Volver.UseAccentColor = false;
            this.Btn_Volver.UseVisualStyleBackColor = true;
            this.Btn_Volver.Click += new System.EventHandler(this.Btn_Volver_Click);
            // 
            // Btn_Limpiar
            // 
            this.Btn_Limpiar.AutoSize = false;
            this.Btn_Limpiar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.Btn_Limpiar.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.Btn_Limpiar.Depth = 0;
            this.Btn_Limpiar.HighEmphasis = true;
            this.Btn_Limpiar.Icon = global::WindowsFormsApp1.Properties.Resources.icons8_clear_32;
            this.Btn_Limpiar.Location = new System.Drawing.Point(703, 391);
            this.Btn_Limpiar.Margin = new System.Windows.Forms.Padding(4, 8, 4, 8);
            this.Btn_Limpiar.MouseState = MaterialSkin.MouseState.HOVER;
            this.Btn_Limpiar.Name = "Btn_Limpiar";
            this.Btn_Limpiar.NoAccentTextColor = System.Drawing.Color.Empty;
            this.Btn_Limpiar.Size = new System.Drawing.Size(179, 68);
            this.Btn_Limpiar.TabIndex = 86;
            this.Btn_Limpiar.Text = "Limpiar";
            this.Btn_Limpiar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.Btn_Limpiar.UseAccentColor = false;
            this.Btn_Limpiar.UseVisualStyleBackColor = true;
            this.Btn_Limpiar.Click += new System.EventHandler(this.Btn_Limpiar_Click);
            // 
            // Txt_Buscar
            // 
            this.Txt_Buscar.AnimateReadOnly = false;
            this.Txt_Buscar.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.Txt_Buscar.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.Txt_Buscar.Depth = 0;
            this.Txt_Buscar.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.Txt_Buscar.HideSelection = true;
            this.Txt_Buscar.Hint = "Buscar";
            this.Txt_Buscar.LeadingIcon = null;
            this.Txt_Buscar.Location = new System.Drawing.Point(3, 327);
            this.Txt_Buscar.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Txt_Buscar.MaxLength = 32767;
            this.Txt_Buscar.MouseState = MaterialSkin.MouseState.OUT;
            this.Txt_Buscar.Name = "Txt_Buscar";
            this.Txt_Buscar.PasswordChar = '\0';
            this.Txt_Buscar.PrefixSuffixText = null;
            this.Txt_Buscar.ReadOnly = false;
            this.Txt_Buscar.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Txt_Buscar.SelectedText = "";
            this.Txt_Buscar.SelectionLength = 0;
            this.Txt_Buscar.SelectionStart = 0;
            this.Txt_Buscar.ShortcutsEnabled = true;
            this.Txt_Buscar.Size = new System.Drawing.Size(418, 36);
            this.Txt_Buscar.TabIndex = 85;
            this.Txt_Buscar.TabStop = false;
            this.Txt_Buscar.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.Txt_Buscar.TrailingIcon = null;
            this.Txt_Buscar.UseSystemPasswordChar = false;
            this.Txt_Buscar.UseTallSize = false;
            // 
            // materialDivider2
            // 
            this.materialDivider2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.materialDivider2.Depth = 0;
            this.materialDivider2.Location = new System.Drawing.Point(0, 319);
            this.materialDivider2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.materialDivider2.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialDivider2.Name = "materialDivider2";
            this.materialDivider2.Size = new System.Drawing.Size(677, 55);
            this.materialDivider2.TabIndex = 84;
            this.materialDivider2.Text = "materialDivider2";
            // 
            // materialDivider1
            // 
            this.materialDivider1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.materialDivider1.Depth = 0;
            this.materialDivider1.Location = new System.Drawing.Point(684, 130);
            this.materialDivider1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.materialDivider1.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialDivider1.Name = "materialDivider1";
            this.materialDivider1.Size = new System.Drawing.Size(216, 589);
            this.materialDivider1.TabIndex = 83;
            this.materialDivider1.Text = "materialDivider1";
            // 
            // Cbo_Origen
            // 
            this.Cbo_Origen.AutoResize = false;
            this.Cbo_Origen.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.Cbo_Origen.Depth = 0;
            this.Cbo_Origen.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.Cbo_Origen.DropDownHeight = 174;
            this.Cbo_Origen.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.Cbo_Origen.DropDownWidth = 121;
            this.Cbo_Origen.Enabled = false;
            this.Cbo_Origen.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.Cbo_Origen.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.Cbo_Origen.FormattingEnabled = true;
            this.Cbo_Origen.Hint = "Origen";
            this.Cbo_Origen.IntegralHeight = false;
            this.Cbo_Origen.ItemHeight = 43;
            this.Cbo_Origen.Items.AddRange(new object[] {
            "Cochabamba",
            "La Paz",
            "Tarija"});
            this.Cbo_Origen.Location = new System.Drawing.Point(7, 251);
            this.Cbo_Origen.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Cbo_Origen.MaxDropDownItems = 4;
            this.Cbo_Origen.MouseState = MaterialSkin.MouseState.OUT;
            this.Cbo_Origen.Name = "Cbo_Origen";
            this.Cbo_Origen.Size = new System.Drawing.Size(670, 49);
            this.Cbo_Origen.StartIndex = 0;
            this.Cbo_Origen.TabIndex = 79;
            // 
            // Txt_Nombre
            // 
            this.Txt_Nombre.AnimateReadOnly = false;
            this.Txt_Nombre.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.Txt_Nombre.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.Txt_Nombre.Depth = 0;
            this.Txt_Nombre.Enabled = false;
            this.Txt_Nombre.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.Txt_Nombre.HideSelection = true;
            this.Txt_Nombre.Hint = "Nombre";
            this.Txt_Nombre.LeadingIcon = null;
            this.Txt_Nombre.Location = new System.Drawing.Point(7, 130);
            this.Txt_Nombre.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Txt_Nombre.MaxLength = 32767;
            this.Txt_Nombre.MouseState = MaterialSkin.MouseState.OUT;
            this.Txt_Nombre.Name = "Txt_Nombre";
            this.Txt_Nombre.PasswordChar = '\0';
            this.Txt_Nombre.PrefixSuffixText = null;
            this.Txt_Nombre.ReadOnly = false;
            this.Txt_Nombre.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Txt_Nombre.SelectedText = "";
            this.Txt_Nombre.SelectionLength = 0;
            this.Txt_Nombre.SelectionStart = 0;
            this.Txt_Nombre.ShortcutsEnabled = true;
            this.Txt_Nombre.Size = new System.Drawing.Size(670, 48);
            this.Txt_Nombre.TabIndex = 75;
            this.Txt_Nombre.TabStop = false;
            this.Txt_Nombre.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.Txt_Nombre.TrailingIcon = null;
            this.Txt_Nombre.UseSystemPasswordChar = false;
            // 
            // Lsv_Distribuidora
            // 
            this.Lsv_Distribuidora.AutoSizeTable = false;
            this.Lsv_Distribuidora.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.Lsv_Distribuidora.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.Lsv_Distribuidora.Depth = 0;
            this.Lsv_Distribuidora.FullRowSelect = true;
            this.Lsv_Distribuidora.HideSelection = false;
            this.Lsv_Distribuidora.Location = new System.Drawing.Point(0, 373);
            this.Lsv_Distribuidora.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Lsv_Distribuidora.MinimumSize = new System.Drawing.Size(225, 125);
            this.Lsv_Distribuidora.MouseLocation = new System.Drawing.Point(-1, -1);
            this.Lsv_Distribuidora.MouseState = MaterialSkin.MouseState.OUT;
            this.Lsv_Distribuidora.Name = "Lsv_Distribuidora";
            this.Lsv_Distribuidora.OwnerDraw = true;
            this.Lsv_Distribuidora.Size = new System.Drawing.Size(677, 346);
            this.Lsv_Distribuidora.TabIndex = 74;
            this.Lsv_Distribuidora.UseCompatibleStateImageBehavior = false;
            this.Lsv_Distribuidora.View = System.Windows.Forms.View.Details;
            this.Lsv_Distribuidora.SelectedIndexChanged += new System.EventHandler(this.Lsv_Distribuidora_SelectedIndexChanged);
            // 
            // Txt_Ubicacion
            // 
            this.Txt_Ubicacion.AnimateReadOnly = false;
            this.Txt_Ubicacion.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.Txt_Ubicacion.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.Txt_Ubicacion.Depth = 0;
            this.Txt_Ubicacion.Enabled = false;
            this.Txt_Ubicacion.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.Txt_Ubicacion.HideSelection = true;
            this.Txt_Ubicacion.Hint = "Ubicacion";
            this.Txt_Ubicacion.LeadingIcon = null;
            this.Txt_Ubicacion.Location = new System.Drawing.Point(7, 186);
            this.Txt_Ubicacion.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Txt_Ubicacion.MaxLength = 32767;
            this.Txt_Ubicacion.MouseState = MaterialSkin.MouseState.OUT;
            this.Txt_Ubicacion.Name = "Txt_Ubicacion";
            this.Txt_Ubicacion.PasswordChar = '\0';
            this.Txt_Ubicacion.PrefixSuffixText = null;
            this.Txt_Ubicacion.ReadOnly = false;
            this.Txt_Ubicacion.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Txt_Ubicacion.SelectedText = "";
            this.Txt_Ubicacion.SelectionLength = 0;
            this.Txt_Ubicacion.SelectionStart = 0;
            this.Txt_Ubicacion.ShortcutsEnabled = true;
            this.Txt_Ubicacion.Size = new System.Drawing.Size(670, 48);
            this.Txt_Ubicacion.TabIndex = 75;
            this.Txt_Ubicacion.TabStop = false;
            this.Txt_Ubicacion.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.Txt_Ubicacion.TrailingIcon = null;
            this.Txt_Ubicacion.UseSystemPasswordChar = false;
            // 
            // UC_TablaDistribuidora
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.Btn_Cancelar);
            this.Controls.Add(this.Btn_Guardar);
            this.Controls.Add(this.Btn_Eliminar);
            this.Controls.Add(this.Btn_Actualizar);
            this.Controls.Add(this.Btn_Nuevo);
            this.Controls.Add(this.Btn_Buscar);
            this.Controls.Add(this.Btn_Volver);
            this.Controls.Add(this.Btn_Limpiar);
            this.Controls.Add(this.Txt_Buscar);
            this.Controls.Add(this.materialDivider2);
            this.Controls.Add(this.materialDivider1);
            this.Controls.Add(this.Cbo_Origen);
            this.Controls.Add(this.Txt_Ubicacion);
            this.Controls.Add(this.Txt_Nombre);
            this.Controls.Add(this.Lsv_Distribuidora);
            this.Controls.Add(this.Lbl_Nombre);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "UC_TablaDistribuidora";
            this.Size = new System.Drawing.Size(900, 722);
            this.Load += new System.EventHandler(this.UC_TablaDistribuidora_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private MaterialSkin.Controls.MaterialLabel Lbl_Nombre;
        private MaterialSkin.Controls.MaterialButton Btn_Cancelar;
        private MaterialSkin.Controls.MaterialButton Btn_Guardar;
        private MaterialSkin.Controls.MaterialButton Btn_Eliminar;
        private MaterialSkin.Controls.MaterialButton Btn_Actualizar;
        private MaterialSkin.Controls.MaterialButton Btn_Nuevo;
        private MaterialSkin.Controls.MaterialButton Btn_Buscar;
        private MaterialSkin.Controls.MaterialButton Btn_Volver;
        private MaterialSkin.Controls.MaterialButton Btn_Limpiar;
        private MaterialSkin.Controls.MaterialTextBox2 Txt_Buscar;
        private MaterialSkin.Controls.MaterialDivider materialDivider2;
        private MaterialSkin.Controls.MaterialDivider materialDivider1;
        private MaterialSkin.Controls.MaterialComboBox Cbo_Origen;
        private MaterialSkin.Controls.MaterialTextBox2 Txt_Nombre;
        private MaterialSkin.Controls.MaterialListView Lsv_Distribuidora;
        private MaterialSkin.Controls.MaterialTextBox2 Txt_Ubicacion;
    }
}
