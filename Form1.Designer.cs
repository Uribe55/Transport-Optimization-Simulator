namespace WindowsFormsApp1
{
    partial class Fmr_Principal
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

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Fmr_Principal));
            this.TabCrl_Principal = new MaterialSkin.Controls.MaterialTabControl();
            this.tab_Cliente = new System.Windows.Forms.TabPage();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.Dtp_Fecha = new System.Windows.Forms.DateTimePicker();
            this.Cbo_Destino = new MaterialSkin.Controls.MaterialComboBox();
            this.Cbo_Origen = new MaterialSkin.Controls.MaterialComboBox();
            this.Btn_ConfirmarEnvio = new MaterialSkin.Controls.MaterialButton();
            this.Txt_CantidadPaquetes = new MaterialSkin.Controls.MaterialTextBox2();
            this.Txt_Kg = new MaterialSkin.Controls.MaterialTextBox2();
            this.Txt_ApMat = new MaterialSkin.Controls.MaterialTextBox2();
            this.Txt_ApPat = new MaterialSkin.Controls.MaterialTextBox2();
            this.Txt_Nombre = new MaterialSkin.Controls.MaterialTextBox2();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.tab_Transporte = new System.Windows.Forms.TabPage();
            this.Btn_Volver = new MaterialSkin.Controls.MaterialButton();
            this.Btn_Continuar = new MaterialSkin.Controls.MaterialButton();
            this.panel1 = new System.Windows.Forms.Panel();
            this.tab_BaseDatos = new System.Windows.Forms.TabPage();
            this.Btn_VolverBD = new MaterialSkin.Controls.MaterialButton();
            this.Btn_ContinuarBD = new MaterialSkin.Controls.MaterialButton();
            this.panel2 = new System.Windows.Forms.Panel();
            this.tab_Salir = new System.Windows.Forms.TabPage();
            this.TabCrl_Principal.SuspendLayout();
            this.tab_Cliente.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.tab_Transporte.SuspendLayout();
            this.tab_BaseDatos.SuspendLayout();
            this.SuspendLayout();
            // 
            // TabCrl_Principal
            // 
            this.TabCrl_Principal.Controls.Add(this.tab_Cliente);
            this.TabCrl_Principal.Controls.Add(this.tab_Transporte);
            this.TabCrl_Principal.Controls.Add(this.tab_BaseDatos);
            this.TabCrl_Principal.Controls.Add(this.tab_Salir);
            this.TabCrl_Principal.Depth = 0;
            this.TabCrl_Principal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TabCrl_Principal.ImageList = this.imageList1;
            this.TabCrl_Principal.Location = new System.Drawing.Point(0, 24);
            this.TabCrl_Principal.MouseState = MaterialSkin.MouseState.HOVER;
            this.TabCrl_Principal.Multiline = true;
            this.TabCrl_Principal.Name = "TabCrl_Principal";
            this.TabCrl_Principal.SelectedIndex = 0;

            this.TabCrl_Principal.Size = new System.Drawing.Size(887, 675);
            this.TabCrl_Principal.Size = new System.Drawing.Size(865, 619);
            this.TabCrl_Principal.Size = new System.Drawing.Size(883, 666);
            this.TabCrl_Principal.TabIndex = 0;
            this.TabCrl_Principal.SelectedIndexChanged += new System.EventHandler(this.TabCrl_Principal_SelectedIndexChanged);
            // 
            // tab_Cliente
            // 
            this.tab_Cliente.Controls.Add(this.Dtp_Fecha);
            this.tab_Cliente.Controls.Add(this.Cbo_Destino);
            this.tab_Cliente.Controls.Add(this.Cbo_Origen);
            this.tab_Cliente.Controls.Add(this.Btn_ConfirmarEnvio);
            this.tab_Cliente.Controls.Add(this.Txt_CantidadPaquetes);
            this.tab_Cliente.Controls.Add(this.Txt_Kg);
            this.tab_Cliente.Controls.Add(this.Txt_ApMat);
            this.tab_Cliente.Controls.Add(this.Txt_ApPat);
            this.tab_Cliente.Controls.Add(this.Txt_Nombre);
            this.tab_Cliente.Controls.Add(this.pictureBox1);
            this.tab_Cliente.ImageKey = "icons8-user-32.png";
            this.tab_Cliente.Location = new System.Drawing.Point(4, 39);
            this.tab_Cliente.Name = "tab_Cliente";
            this.tab_Cliente.Padding = new System.Windows.Forms.Padding(3);
            this.tab_Cliente.Size = new System.Drawing.Size(879, 632);
            this.tab_Cliente.Size = new System.Drawing.Size(857, 576);
            this.tab_Cliente.Size = new System.Drawing.Size(875, 623);
            this.tab_Cliente.TabIndex = 3;
            this.tab_Cliente.Text = "Cliente";
            this.tab_Cliente.UseVisualStyleBackColor = true;
            this.tab_Cliente.Click += new System.EventHandler(this.tab_Usuario_Click);
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "icons8-database-48.png");
            this.imageList1.Images.SetKeyName(1, "icons8-exit-48.png");
            this.imageList1.Images.SetKeyName(2, "icons8-truck-50.png");
            this.imageList1.Images.SetKeyName(3, "icons8-user-32.png");
            this.imageList1.Images.SetKeyName(4, "icons8-refresh-32.png");
            // 
            // Dtp_Fecha
            // 
            this.Dtp_Fecha.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.Dtp_Fecha.Location = new System.Drawing.Point(442, 377);
            this.Dtp_Fecha.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.Dtp_Fecha.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.Dtp_Fecha.Name = "Dtp_Fecha";
            this.Dtp_Fecha.Size = new System.Drawing.Size(250, 37);
            this.Dtp_Fecha.TabIndex = 15;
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
            this.Cbo_Destino.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.Cbo_Destino.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.Cbo_Destino.FormattingEnabled = true;
            this.Cbo_Destino.Hint = "Destino";
            this.Cbo_Destino.IntegralHeight = false;
            this.Cbo_Destino.ItemHeight = 43;
            this.Cbo_Destino.Items.AddRange(new object[] {
            "Santa Cruz",
            "Sucre",
            "Oruro"});
            this.Cbo_Destino.Location = new System.Drawing.Point(406, 411);
            this.Cbo_Destino.MaxDropDownItems = 4;
            this.Cbo_Destino.MouseState = MaterialSkin.MouseState.OUT;
            this.Cbo_Destino.Name = "Cbo_Destino";
            this.Cbo_Destino.Size = new System.Drawing.Size(286, 49);
            this.Cbo_Destino.StartIndex = 0;
            this.Cbo_Destino.TabIndex = 14;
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
            this.Cbo_Origen.Location = new System.Drawing.Point(112, 411);
            this.Cbo_Origen.MaxDropDownItems = 4;
            this.Cbo_Origen.MouseState = MaterialSkin.MouseState.OUT;
            this.Cbo_Origen.Name = "Cbo_Origen";
            this.Cbo_Origen.Size = new System.Drawing.Size(286, 49);
            this.Cbo_Origen.StartIndex = 0;
            this.Cbo_Origen.TabIndex = 13;
            // 
            // Btn_ConfirmarEnvio
            // 
            this.Btn_ConfirmarEnvio.AutoSize = false;
            this.Btn_ConfirmarEnvio.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.Btn_ConfirmarEnvio.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Dense;
            this.Btn_ConfirmarEnvio.Depth = 0;
            this.Btn_ConfirmarEnvio.HighEmphasis = true;
            this.Btn_ConfirmarEnvio.Icon = null;
            this.Btn_ConfirmarEnvio.Location = new System.Drawing.Point(112, 469);
            this.Btn_ConfirmarEnvio.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.Btn_ConfirmarEnvio.MouseState = MaterialSkin.MouseState.HOVER;
            this.Btn_ConfirmarEnvio.Name = "Btn_ConfirmarEnvio";
            this.Btn_ConfirmarEnvio.NoAccentTextColor = System.Drawing.Color.Empty;
            this.Btn_ConfirmarEnvio.Size = new System.Drawing.Size(580, 50);
            this.Btn_ConfirmarEnvio.TabIndex = 12;
            this.Btn_ConfirmarEnvio.Text = "Confirmar Envio";
            this.Btn_ConfirmarEnvio.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.Btn_ConfirmarEnvio.UseAccentColor = false;
            this.Btn_ConfirmarEnvio.UseVisualStyleBackColor = true;
            this.Btn_ConfirmarEnvio.Click += new System.EventHandler(this.Btn_ConfirmarEnvio_Click);
            // 
            // Txt_CantidadPaquetes
            // 
            this.Txt_CantidadPaquetes.AnimateReadOnly = false;
            this.Txt_CantidadPaquetes.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.Txt_CantidadPaquetes.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.Txt_CantidadPaquetes.Depth = 0;
            this.Txt_CantidadPaquetes.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.Txt_CantidadPaquetes.HideSelection = true;
            this.Txt_CantidadPaquetes.Hint = "Cantidad de Encomineda(s)";
            this.Txt_CantidadPaquetes.LeadingIcon = null;
            this.Txt_CantidadPaquetes.Location = new System.Drawing.Point(442, 320);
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
            this.Txt_CantidadPaquetes.Size = new System.Drawing.Size(250, 48);
            this.Txt_CantidadPaquetes.TabIndex = 10;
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
            this.Txt_Kg.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.Txt_Kg.HideSelection = true;
            this.Txt_Kg.Hint = "Peso de Encomienda(s) en Kg";
            this.Txt_Kg.LeadingIcon = null;
            this.Txt_Kg.Location = new System.Drawing.Point(442, 261);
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
            this.Txt_Kg.Size = new System.Drawing.Size(250, 48);
            this.Txt_Kg.TabIndex = 5;
            this.Txt_Kg.TabStop = false;
            this.Txt_Kg.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.Txt_Kg.TrailingIcon = null;
            this.Txt_Kg.UseSystemPasswordChar = false;
            // 
            // Txt_ApMat
            // 
            this.Txt_ApMat.AnimateReadOnly = false;
            this.Txt_ApMat.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.Txt_ApMat.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.Txt_ApMat.Depth = 0;
            this.Txt_ApMat.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.Txt_ApMat.HideSelection = true;
            this.Txt_ApMat.Hint = "Apellido Materno";
            this.Txt_ApMat.LeadingIcon = null;
            this.Txt_ApMat.Location = new System.Drawing.Point(442, 200);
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
            this.Txt_ApMat.Size = new System.Drawing.Size(250, 48);
            this.Txt_ApMat.TabIndex = 4;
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
            this.Txt_ApPat.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.Txt_ApPat.HideSelection = true;
            this.Txt_ApPat.Hint = "Apellido Paterno";
            this.Txt_ApPat.LeadingIcon = null;
            this.Txt_ApPat.Location = new System.Drawing.Point(442, 139);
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
            this.Txt_ApPat.Size = new System.Drawing.Size(250, 48);
            this.Txt_ApPat.TabIndex = 3;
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
            this.Txt_Nombre.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.Txt_Nombre.HideSelection = true;
            this.Txt_Nombre.Hint = "Nombre";
            this.Txt_Nombre.LeadingIcon = null;
            this.Txt_Nombre.Location = new System.Drawing.Point(442, 76);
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
            this.Txt_Nombre.Size = new System.Drawing.Size(250, 48);
            this.Txt_Nombre.TabIndex = 2;
            this.Txt_Nombre.TabStop = false;
            this.Txt_Nombre.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.Txt_Nombre.TrailingIcon = null;
            this.Txt_Nombre.UseSystemPasswordChar = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::WindowsFormsApp1.Properties.Resources.Person_Image;
            this.pictureBox1.Location = new System.Drawing.Point(112, 76);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(325, 325);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // tab_Transporte
            // 
            this.tab_Transporte.Controls.Add(this.Btn_Volver);
            this.tab_Transporte.Controls.Add(this.Btn_Continuar);
            this.tab_Transporte.Controls.Add(this.panel1);
            this.tab_Transporte.ImageKey = "icons8-truck-50.png";
            this.tab_Transporte.Location = new System.Drawing.Point(4, 39);
            this.tab_Transporte.Name = "tab_Transporte";
            this.tab_Transporte.Padding = new System.Windows.Forms.Padding(3);
            this.tab_Transporte.Size = new System.Drawing.Size(857, 576);
            this.tab_Transporte.Size = new System.Drawing.Size(839, 529);
            this.tab_Transporte.TabIndex = 0;
            this.tab_Transporte.Text = "Transporte";
            this.tab_Transporte.UseVisualStyleBackColor = true;
            // 
            // Btn_Volver
            // 
            this.Btn_Volver.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.Btn_Volver.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.Btn_Volver.Depth = 0;
            this.Btn_Volver.HighEmphasis = true;
            this.Btn_Volver.Icon = null;
            this.Btn_Volver.Location = new System.Drawing.Point(7, 9);
            this.Btn_Volver.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.Btn_Volver.MouseState = MaterialSkin.MouseState.HOVER;
            this.Btn_Volver.Name = "Btn_Volver";
            this.Btn_Volver.NoAccentTextColor = System.Drawing.Color.Empty;
            this.Btn_Volver.Size = new System.Drawing.Size(76, 36);
            this.Btn_Volver.TabIndex = 5;
            this.Btn_Volver.Text = "Volver";
            this.Btn_Volver.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.Btn_Volver.UseAccentColor = false;
            this.Btn_Volver.UseVisualStyleBackColor = true;
            // 
            // Btn_Continuar
            // 
            this.Btn_Continuar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.Btn_Continuar.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.Btn_Continuar.Depth = 0;
            this.Btn_Continuar.HighEmphasis = true;
            this.Btn_Continuar.Icon = null;
            this.Btn_Continuar.Location = new System.Drawing.Point(695, 9);
            this.Btn_Continuar.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.Btn_Continuar.MouseState = MaterialSkin.MouseState.HOVER;
            this.Btn_Continuar.Name = "Btn_Continuar";
            this.Btn_Continuar.NoAccentTextColor = System.Drawing.Color.Empty;
            this.Btn_Continuar.Size = new System.Drawing.Size(104, 36);
            this.Btn_Continuar.TabIndex = 4;
            this.Btn_Continuar.Text = "Continuar";
            this.Btn_Continuar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.Btn_Continuar.UseAccentColor = false;
            this.Btn_Continuar.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(3, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(851, 570);
            this.panel1.Size = new System.Drawing.Size(833, 523);
            this.panel1.TabIndex = 6;
            // 
            // tab_BaseDatos
            // 
            this.tab_BaseDatos.Controls.Add(this.Btn_VolverBD);
            this.tab_BaseDatos.Controls.Add(this.Btn_ContinuarBD);
            this.tab_BaseDatos.Controls.Add(this.panel2);
            this.tab_BaseDatos.ImageKey = "icons8-database-48.png";
            this.tab_BaseDatos.Location = new System.Drawing.Point(4, 39);
            this.tab_BaseDatos.Name = "tab_BaseDatos";
            this.tab_BaseDatos.Padding = new System.Windows.Forms.Padding(3);
            this.tab_BaseDatos.Size = new System.Drawing.Size(857, 576);
            this.tab_BaseDatos.Size = new System.Drawing.Size(839, 529);
            this.tab_BaseDatos.TabIndex = 1;
            this.tab_BaseDatos.Text = "Base de Datos";
            this.tab_BaseDatos.UseVisualStyleBackColor = true;
            // 
            // Btn_VolverBD
            // 
            this.Btn_VolverBD.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.Btn_VolverBD.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.Btn_VolverBD.Depth = 0;
            this.Btn_VolverBD.HighEmphasis = true;
            this.Btn_VolverBD.Icon = null;
            this.Btn_VolverBD.Location = new System.Drawing.Point(7, 9);
            this.Btn_VolverBD.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.Btn_VolverBD.MouseState = MaterialSkin.MouseState.HOVER;
            this.Btn_VolverBD.Name = "Btn_VolverBD";
            this.Btn_VolverBD.NoAccentTextColor = System.Drawing.Color.Empty;
            this.Btn_VolverBD.Size = new System.Drawing.Size(76, 36);
            this.Btn_VolverBD.TabIndex = 8;
            this.Btn_VolverBD.Text = "Volver";
            this.Btn_VolverBD.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.Btn_VolverBD.UseAccentColor = false;
            this.Btn_VolverBD.UseVisualStyleBackColor = true;
            // 
            // Btn_ContinuarBD
            // 
            this.Btn_ContinuarBD.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.Btn_ContinuarBD.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.Btn_ContinuarBD.Depth = 0;
            this.Btn_ContinuarBD.HighEmphasis = true;
            this.Btn_ContinuarBD.Icon = null;
            this.Btn_ContinuarBD.Location = new System.Drawing.Point(695, 9);
            this.Btn_ContinuarBD.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.Btn_ContinuarBD.MouseState = MaterialSkin.MouseState.HOVER;
            this.Btn_ContinuarBD.Name = "Btn_ContinuarBD";
            this.Btn_ContinuarBD.NoAccentTextColor = System.Drawing.Color.Empty;
            this.Btn_ContinuarBD.Size = new System.Drawing.Size(104, 36);
            this.Btn_ContinuarBD.TabIndex = 7;
            this.Btn_ContinuarBD.Text = "Continuar";
            this.Btn_ContinuarBD.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.Btn_ContinuarBD.UseAccentColor = false;
            this.Btn_ContinuarBD.UseVisualStyleBackColor = true;
            // 
            // panel2
            // 
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(3, 3);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(851, 570);
            this.panel2.Size = new System.Drawing.Size(833, 523);
            this.panel2.TabIndex = 9;
            // 
            // tab_Salir
            // 
            this.tab_Salir.ImageKey = "icons8-exit-48.png";
            this.tab_Salir.Location = new System.Drawing.Point(4, 39);
            this.tab_Salir.Name = "tab_Salir";
            this.tab_Salir.Size = new System.Drawing.Size(857, 576);
            this.tab_Salir.Size = new System.Drawing.Size(839, 529);
            this.tab_Salir.TabIndex = 2;
            this.tab_Salir.Text = "Salir";
            this.tab_Salir.UseVisualStyleBackColor = true;
            // 
            // Fmr_Principal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(16F, 30F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;

            this.ClientSize = new System.Drawing.Size(890, 703);


            this.ClientSize = new System.Drawing.Size(868, 647);

            this.ClientSize = new System.Drawing.Size(886, 694);
            this.Controls.Add(this.TabCrl_Principal);
            this.DrawerAutoShow = true;
            this.DrawerShowIconsWhenHidden = true;
            this.DrawerTabControl = this.TabCrl_Principal;
            this.DrawerUseColors = true;
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.FormStyle = MaterialSkin.Controls.MaterialForm.FormStyles.ActionBar_None;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "Fmr_Principal";
            this.Padding = new System.Windows.Forms.Padding(0, 24, 3, 4);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = " ";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.TabCrl_Principal.ResumeLayout(false);
            this.tab_Cliente.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.tab_Transporte.ResumeLayout(false);
            this.tab_Transporte.PerformLayout();
            this.tab_BaseDatos.ResumeLayout(false);
            this.tab_BaseDatos.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private MaterialSkin.Controls.MaterialTabControl TabCrl_Principal;
        private System.Windows.Forms.TabPage tab_Transporte;
        private System.Windows.Forms.TabPage tab_BaseDatos;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.TabPage tab_Salir;
        private MaterialSkin.Controls.MaterialButton Btn_Volver;
        private MaterialSkin.Controls.MaterialButton Btn_Continuar;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TabPage tab_Cliente;
        private MaterialSkin.Controls.MaterialButton Btn_VolverBD;
        private MaterialSkin.Controls.MaterialButton Btn_ContinuarBD;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.DateTimePicker Dtp_Fecha;
        private MaterialSkin.Controls.MaterialComboBox Cbo_Destino;
        private MaterialSkin.Controls.MaterialComboBox Cbo_Origen;
        private MaterialSkin.Controls.MaterialButton Btn_ConfirmarEnvio;
        private MaterialSkin.Controls.MaterialTextBox2 Txt_CantidadPaquetes;
        private MaterialSkin.Controls.MaterialTextBox2 Txt_Kg;
        private MaterialSkin.Controls.MaterialTextBox2 Txt_ApMat;
        private MaterialSkin.Controls.MaterialTextBox2 Txt_ApPat;
        private MaterialSkin.Controls.MaterialTextBox2 Txt_Nombre;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}

