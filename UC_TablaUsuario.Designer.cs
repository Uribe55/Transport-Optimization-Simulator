namespace WindowsFormsApp1
{
    partial class UC_TablaUsuario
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
            this.Txt_CantidadPaquetes = new MaterialSkin.Controls.MaterialTextBox2();
            this.Txt_Kg = new MaterialSkin.Controls.MaterialTextBox2();
            this.Cbo_Destino = new MaterialSkin.Controls.MaterialComboBox();
            this.Cbo_Origen = new MaterialSkin.Controls.MaterialComboBox();
            this.Dtp_Fecha = new System.Windows.Forms.DateTimePicker();
            this.Txt_ApMat = new MaterialSkin.Controls.MaterialTextBox2();
            this.Txt_ApPat = new MaterialSkin.Controls.MaterialTextBox2();
            this.Txt_Nombre = new MaterialSkin.Controls.MaterialTextBox2();
            this.Lsv_BaseDatos = new MaterialSkin.Controls.MaterialListView();
            this.Lbl_Nombre = new MaterialSkin.Controls.MaterialLabel();
            this.SuspendLayout();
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
            this.Btn_Cancelar.TabIndex = 73;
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
            this.Btn_Guardar.TabIndex = 72;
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
            this.Btn_Eliminar.TabIndex = 70;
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
            this.Btn_Actualizar.TabIndex = 69;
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
            this.Btn_Nuevo.TabIndex = 68;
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
            this.Btn_Buscar.Location = new System.Drawing.Point(430, 340);
            this.Btn_Buscar.Margin = new System.Windows.Forms.Padding(4, 8, 4, 8);
            this.Btn_Buscar.MouseState = MaterialSkin.MouseState.HOVER;
            this.Btn_Buscar.Name = "Btn_Buscar";
            this.Btn_Buscar.NoAccentTextColor = System.Drawing.Color.Empty;
            this.Btn_Buscar.Size = new System.Drawing.Size(105, 36);
            this.Btn_Buscar.TabIndex = 67;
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
            this.Btn_Volver.Location = new System.Drawing.Point(557, 340);
            this.Btn_Volver.Margin = new System.Windows.Forms.Padding(4, 8, 4, 8);
            this.Btn_Volver.MouseState = MaterialSkin.MouseState.HOVER;
            this.Btn_Volver.Name = "Btn_Volver";
            this.Btn_Volver.NoAccentTextColor = System.Drawing.Color.Empty;
            this.Btn_Volver.Size = new System.Drawing.Size(104, 36);
            this.Btn_Volver.TabIndex = 66;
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
            this.Btn_Limpiar.TabIndex = 65;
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
            this.Txt_Buscar.Location = new System.Drawing.Point(3, 341);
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
            this.Txt_Buscar.TabIndex = 64;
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
            this.materialDivider2.Location = new System.Drawing.Point(0, 334);
            this.materialDivider2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.materialDivider2.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialDivider2.Name = "materialDivider2";
            this.materialDivider2.Size = new System.Drawing.Size(677, 55);
            this.materialDivider2.TabIndex = 63;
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
            this.materialDivider1.TabIndex = 62;
            this.materialDivider1.Text = "materialDivider1";
            // 
            // Txt_CantidadPaquetes
            // 
            this.Txt_CantidadPaquetes.AnimateReadOnly = false;
            this.Txt_CantidadPaquetes.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.Txt_CantidadPaquetes.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.Txt_CantidadPaquetes.Depth = 0;
            this.Txt_CantidadPaquetes.Enabled = false;
            this.Txt_CantidadPaquetes.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.Txt_CantidadPaquetes.HideSelection = true;
            this.Txt_CantidadPaquetes.Hint = "Cantidad de Encomineda(s)";
            this.Txt_CantidadPaquetes.LeadingIcon = null;
            this.Txt_CantidadPaquetes.Location = new System.Drawing.Point(404, 198);
            this.Txt_CantidadPaquetes.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Txt_CantidadPaquetes.MaxLength = 32767;
            this.Txt_CantidadPaquetes.MouseState = MaterialSkin.MouseState.OUT;
            this.Txt_CantidadPaquetes.Name = "Txt_CantidadPaquetes";
            this.Txt_CantidadPaquetes.PasswordChar = '\0';
            this.Txt_CantidadPaquetes.PrefixSuffixText = null;
            this.Txt_CantidadPaquetes.ReadOnly = false;
            this.Txt_CantidadPaquetes.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Txt_CantidadPaquetes.SelectedText = "";
            this.Txt_CantidadPaquetes.SelectionLength = 0;
            this.Txt_CantidadPaquetes.SelectionStart = 0;
            this.Txt_CantidadPaquetes.ShortcutsEnabled = true;
            this.Txt_CantidadPaquetes.Size = new System.Drawing.Size(270, 48);
            this.Txt_CantidadPaquetes.TabIndex = 61;
            this.Txt_CantidadPaquetes.TabStop = false;
            this.Txt_CantidadPaquetes.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.Txt_CantidadPaquetes.TrailingIcon = null;
            this.Txt_CantidadPaquetes.UseSystemPasswordChar = false;
            // 
            // Txt_Kg
            // 
            this.Txt_Kg.AnimateReadOnly = false;
            this.Txt_Kg.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.Txt_Kg.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.Txt_Kg.Depth = 0;
            this.Txt_Kg.Enabled = false;
            this.Txt_Kg.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.Txt_Kg.HideSelection = true;
            this.Txt_Kg.Hint = "Peso de Encomienda(s) en Kg";
            this.Txt_Kg.LeadingIcon = null;
            this.Txt_Kg.Location = new System.Drawing.Point(404, 130);
            this.Txt_Kg.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Txt_Kg.MaxLength = 32767;
            this.Txt_Kg.MouseState = MaterialSkin.MouseState.OUT;
            this.Txt_Kg.Name = "Txt_Kg";
            this.Txt_Kg.PasswordChar = '\0';
            this.Txt_Kg.PrefixSuffixText = null;
            this.Txt_Kg.ReadOnly = false;
            this.Txt_Kg.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Txt_Kg.SelectedText = "";
            this.Txt_Kg.SelectionLength = 0;
            this.Txt_Kg.SelectionStart = 0;
            this.Txt_Kg.ShortcutsEnabled = true;
            this.Txt_Kg.Size = new System.Drawing.Size(270, 48);
            this.Txt_Kg.TabIndex = 60;
            this.Txt_Kg.TabStop = false;
            this.Txt_Kg.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.Txt_Kg.TrailingIcon = null;
            this.Txt_Kg.UseSystemPasswordChar = false;
            // 
            // Cbo_Destino
            // 
            this.Cbo_Destino.AutoResize = false;
            this.Cbo_Destino.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.Cbo_Destino.Depth = 0;
            this.Cbo_Destino.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.Cbo_Destino.DropDownHeight = 174;
            this.Cbo_Destino.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.Cbo_Destino.DropDownWidth = 121;
            this.Cbo_Destino.Enabled = false;
            this.Cbo_Destino.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.Cbo_Destino.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.Cbo_Destino.FormattingEnabled = true;
            this.Cbo_Destino.Hint = "Destino";
            this.Cbo_Destino.IntegralHeight = false;
            this.Cbo_Destino.ItemHeight = 43;
            this.Cbo_Destino.Items.AddRange(new object[] {
            "Santa Cruz",
            "Sucre",
            "Oruruo"});
            this.Cbo_Destino.Location = new System.Drawing.Point(201, 265);
            this.Cbo_Destino.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Cbo_Destino.MaxDropDownItems = 4;
            this.Cbo_Destino.MouseState = MaterialSkin.MouseState.OUT;
            this.Cbo_Destino.Name = "Cbo_Destino";
            this.Cbo_Destino.Size = new System.Drawing.Size(196, 49);
            this.Cbo_Destino.StartIndex = 0;
            this.Cbo_Destino.TabIndex = 59;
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
            this.Cbo_Origen.Location = new System.Drawing.Point(3, 265);
            this.Cbo_Origen.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Cbo_Origen.MaxDropDownItems = 4;
            this.Cbo_Origen.MouseState = MaterialSkin.MouseState.OUT;
            this.Cbo_Origen.Name = "Cbo_Origen";
            this.Cbo_Origen.Size = new System.Drawing.Size(195, 49);
            this.Cbo_Origen.StartIndex = 0;
            this.Cbo_Origen.TabIndex = 58;
            // 
            // Dtp_Fecha
            // 
            this.Dtp_Fecha.Enabled = false;
            this.Dtp_Fecha.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Dtp_Fecha.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.Dtp_Fecha.Location = new System.Drawing.Point(404, 272);
            this.Dtp_Fecha.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Dtp_Fecha.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.Dtp_Fecha.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.Dtp_Fecha.Name = "Dtp_Fecha";
            this.Dtp_Fecha.Size = new System.Drawing.Size(270, 37);
            this.Dtp_Fecha.TabIndex = 57;
            // 
            // Txt_ApMat
            // 
            this.Txt_ApMat.AnimateReadOnly = false;
            this.Txt_ApMat.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.Txt_ApMat.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.Txt_ApMat.Depth = 0;
            this.Txt_ApMat.Enabled = false;
            this.Txt_ApMat.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.Txt_ApMat.HideSelection = true;
            this.Txt_ApMat.Hint = "Apellido Materno";
            this.Txt_ApMat.LeadingIcon = null;
            this.Txt_ApMat.Location = new System.Drawing.Point(201, 198);
            this.Txt_ApMat.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Txt_ApMat.MaxLength = 32767;
            this.Txt_ApMat.MouseState = MaterialSkin.MouseState.OUT;
            this.Txt_ApMat.Name = "Txt_ApMat";
            this.Txt_ApMat.PasswordChar = '\0';
            this.Txt_ApMat.PrefixSuffixText = null;
            this.Txt_ApMat.ReadOnly = false;
            this.Txt_ApMat.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Txt_ApMat.SelectedText = "";
            this.Txt_ApMat.SelectionLength = 0;
            this.Txt_ApMat.SelectionStart = 0;
            this.Txt_ApMat.ShortcutsEnabled = true;
            this.Txt_ApMat.Size = new System.Drawing.Size(196, 48);
            this.Txt_ApMat.TabIndex = 56;
            this.Txt_ApMat.TabStop = false;
            this.Txt_ApMat.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.Txt_ApMat.TrailingIcon = null;
            this.Txt_ApMat.UseSystemPasswordChar = false;
            // 
            // Txt_ApPat
            // 
            this.Txt_ApPat.AnimateReadOnly = false;
            this.Txt_ApPat.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.Txt_ApPat.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.Txt_ApPat.Depth = 0;
            this.Txt_ApPat.Enabled = false;
            this.Txt_ApPat.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.Txt_ApPat.HideSelection = true;
            this.Txt_ApPat.Hint = "Apellido Paterno";
            this.Txt_ApPat.LeadingIcon = null;
            this.Txt_ApPat.Location = new System.Drawing.Point(3, 198);
            this.Txt_ApPat.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Txt_ApPat.MaxLength = 32767;
            this.Txt_ApPat.MouseState = MaterialSkin.MouseState.OUT;
            this.Txt_ApPat.Name = "Txt_ApPat";
            this.Txt_ApPat.PasswordChar = '\0';
            this.Txt_ApPat.PrefixSuffixText = null;
            this.Txt_ApPat.ReadOnly = false;
            this.Txt_ApPat.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Txt_ApPat.SelectedText = "";
            this.Txt_ApPat.SelectionLength = 0;
            this.Txt_ApPat.SelectionStart = 0;
            this.Txt_ApPat.ShortcutsEnabled = true;
            this.Txt_ApPat.Size = new System.Drawing.Size(196, 48);
            this.Txt_ApPat.TabIndex = 55;
            this.Txt_ApPat.TabStop = false;
            this.Txt_ApPat.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.Txt_ApPat.TrailingIcon = null;
            this.Txt_ApPat.UseSystemPasswordChar = false;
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
            this.Txt_Nombre.Location = new System.Drawing.Point(3, 130);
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
            this.Txt_Nombre.Size = new System.Drawing.Size(395, 48);
            this.Txt_Nombre.TabIndex = 54;
            this.Txt_Nombre.TabStop = false;
            this.Txt_Nombre.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.Txt_Nombre.TrailingIcon = null;
            this.Txt_Nombre.UseSystemPasswordChar = false;
            // 
            // Lsv_BaseDatos
            // 
            this.Lsv_BaseDatos.AutoSizeTable = false;
            this.Lsv_BaseDatos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.Lsv_BaseDatos.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.Lsv_BaseDatos.Depth = 0;
            this.Lsv_BaseDatos.FullRowSelect = true;
            this.Lsv_BaseDatos.HideSelection = false;
            this.Lsv_BaseDatos.Location = new System.Drawing.Point(0, 396);
            this.Lsv_BaseDatos.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Lsv_BaseDatos.MinimumSize = new System.Drawing.Size(225, 125);
            this.Lsv_BaseDatos.MouseLocation = new System.Drawing.Point(-1, -1);
            this.Lsv_BaseDatos.MouseState = MaterialSkin.MouseState.OUT;
            this.Lsv_BaseDatos.Name = "Lsv_BaseDatos";
            this.Lsv_BaseDatos.OwnerDraw = true;
            this.Lsv_BaseDatos.Size = new System.Drawing.Size(677, 322);
            this.Lsv_BaseDatos.TabIndex = 53;
            this.Lsv_BaseDatos.UseCompatibleStateImageBehavior = false;
            this.Lsv_BaseDatos.View = System.Windows.Forms.View.Details;
            this.Lsv_BaseDatos.SelectedIndexChanged += new System.EventHandler(this.Lsv_BaseDatos_SelectedIndexChanged);
            // 
            // Lbl_Nombre
            // 
            this.Lbl_Nombre.AutoSize = true;
            this.Lbl_Nombre.Depth = 0;
            this.Lbl_Nombre.Font = new System.Drawing.Font("Roboto", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.Lbl_Nombre.FontType = MaterialSkin.MaterialSkinManager.fontType.H3;
            this.Lbl_Nombre.Location = new System.Drawing.Point(358, 51);
            this.Lbl_Nombre.MouseState = MaterialSkin.MouseState.HOVER;
            this.Lbl_Nombre.Name = "Lbl_Nombre";
            this.Lbl_Nombre.Size = new System.Drawing.Size(148, 58);
            this.Lbl_Nombre.TabIndex = 52;
            this.Lbl_Nombre.Text = "Cliente";
            // 
            // UC_TablaUsuario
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
            this.Controls.Add(this.Txt_CantidadPaquetes);
            this.Controls.Add(this.Txt_Kg);
            this.Controls.Add(this.Cbo_Destino);
            this.Controls.Add(this.Cbo_Origen);
            this.Controls.Add(this.Dtp_Fecha);
            this.Controls.Add(this.Txt_ApMat);
            this.Controls.Add(this.Txt_ApPat);
            this.Controls.Add(this.Txt_Nombre);
            this.Controls.Add(this.Lsv_BaseDatos);
            this.Controls.Add(this.Lbl_Nombre);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "UC_TablaUsuario";
            this.Size = new System.Drawing.Size(900, 722);
            this.Load += new System.EventHandler(this.UC_TablaUsuario_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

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
        private MaterialSkin.Controls.MaterialTextBox2 Txt_CantidadPaquetes;
        private MaterialSkin.Controls.MaterialTextBox2 Txt_Kg;
        private MaterialSkin.Controls.MaterialComboBox Cbo_Destino;
        private MaterialSkin.Controls.MaterialComboBox Cbo_Origen;
        private System.Windows.Forms.DateTimePicker Dtp_Fecha;
        private MaterialSkin.Controls.MaterialTextBox2 Txt_ApMat;
        private MaterialSkin.Controls.MaterialTextBox2 Txt_ApPat;
        private MaterialSkin.Controls.MaterialTextBox2 Txt_Nombre;
        private MaterialSkin.Controls.MaterialListView Lsv_BaseDatos;
        private MaterialSkin.Controls.MaterialLabel Lbl_Nombre;
    }
}
