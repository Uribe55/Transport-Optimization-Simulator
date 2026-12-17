namespace WindowsFormsApp1
{
    partial class UC_MatrizXij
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
            this.Lsv_MatrizOfertantes = new MaterialSkin.Controls.MaterialListView();
            this.Lsv_MatrizDemandantes = new MaterialSkin.Controls.MaterialListView();
            this.Lbl_Ofertantes = new MaterialSkin.Controls.MaterialLabel();
            this.Lbl_Demandantes = new MaterialSkin.Controls.MaterialLabel();
            this.Swth_Editar = new MaterialSkin.Controls.MaterialSwitch();
            this.Txt_Alpha = new MaterialSkin.Controls.MaterialTextBox2();
            this.Txt_Beta = new MaterialSkin.Controls.MaterialTextBox2();
            this.Txt_Delta = new MaterialSkin.Controls.MaterialTextBox2();
            this.Txt_Gamma = new MaterialSkin.Controls.MaterialTextBox2();
            this.Txt_Demanda = new MaterialSkin.Controls.MaterialTextBox2();
            this.Txt_TiempoDemanda = new MaterialSkin.Controls.MaterialTextBox2();
            this.Txt_TiempoOferta = new MaterialSkin.Controls.MaterialTextBox2();
            this.Txt_Oferta = new MaterialSkin.Controls.MaterialTextBox2();
            this.Btn_Comparar = new MaterialSkin.Controls.MaterialButton();
            this.Btn_Generar = new MaterialSkin.Controls.MaterialButton();
            this.Cbo_Demandantes = new MaterialSkin.Controls.MaterialComboBox();
            this.Cbo_Ofertantes = new MaterialSkin.Controls.MaterialComboBox();
            this.SuspendLayout();
            // 
            // Lbl_Nombre
            // 
            this.Lbl_Nombre.AutoSize = true;
            this.Lbl_Nombre.Depth = 0;
            this.Lbl_Nombre.Font = new System.Drawing.Font("Roboto", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.Lbl_Nombre.FontType = MaterialSkin.MaterialSkinManager.fontType.H3;
            this.Lbl_Nombre.Location = new System.Drawing.Point(178, 21);
            this.Lbl_Nombre.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.Lbl_Nombre.MouseState = MaterialSkin.MouseState.HOVER;
            this.Lbl_Nombre.Name = "Lbl_Nombre";
            this.Lbl_Nombre.Size = new System.Drawing.Size(202, 58);
            this.Lbl_Nombre.TabIndex = 10;
            this.Lbl_Nombre.Text = "Matriz Xij";
            // 
            // Lsv_MatrizOfertantes
            // 
            this.Lsv_MatrizOfertantes.Activation = System.Windows.Forms.ItemActivation.OneClick;
            this.Lsv_MatrizOfertantes.AutoSizeTable = true;
            this.Lsv_MatrizOfertantes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.Lsv_MatrizOfertantes.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.Lsv_MatrizOfertantes.Depth = 0;
            this.Lsv_MatrizOfertantes.Font = new System.Drawing.Font("Microsoft Sans Serif", 25.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lsv_MatrizOfertantes.FullRowSelect = true;
            this.Lsv_MatrizOfertantes.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.None;
            this.Lsv_MatrizOfertantes.HideSelection = false;
            this.Lsv_MatrizOfertantes.ImeMode = System.Windows.Forms.ImeMode.On;
            this.Lsv_MatrizOfertantes.Location = new System.Drawing.Point(50, 145);
            this.Lsv_MatrizOfertantes.Margin = new System.Windows.Forms.Padding(2);
            this.Lsv_MatrizOfertantes.MinimumSize = new System.Drawing.Size(150, 81);
            this.Lsv_MatrizOfertantes.MouseLocation = new System.Drawing.Point(-1, -1);
            this.Lsv_MatrizOfertantes.MouseState = MaterialSkin.MouseState.OUT;
            this.Lsv_MatrizOfertantes.Name = "Lsv_MatrizOfertantes";
            this.Lsv_MatrizOfertantes.OwnerDraw = true;
            this.Lsv_MatrizOfertantes.Scrollable = false;
            this.Lsv_MatrizOfertantes.Size = new System.Drawing.Size(150, 81);
            this.Lsv_MatrizOfertantes.TabIndex = 12;
            this.Lsv_MatrizOfertantes.UseCompatibleStateImageBehavior = false;
            this.Lsv_MatrizOfertantes.View = System.Windows.Forms.View.Details;
            // 
            // Lsv_MatrizDemandantes
            // 
            this.Lsv_MatrizDemandantes.Activation = System.Windows.Forms.ItemActivation.OneClick;
            this.Lsv_MatrizDemandantes.AutoSizeTable = true;
            this.Lsv_MatrizDemandantes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.Lsv_MatrizDemandantes.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.Lsv_MatrizDemandantes.Depth = 0;
            this.Lsv_MatrizDemandantes.Font = new System.Drawing.Font("Microsoft Sans Serif", 25.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Lsv_MatrizDemandantes.FullRowSelect = true;
            this.Lsv_MatrizDemandantes.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.None;
            this.Lsv_MatrizDemandantes.HideSelection = false;
            this.Lsv_MatrizDemandantes.ImeMode = System.Windows.Forms.ImeMode.On;
            this.Lsv_MatrizDemandantes.Location = new System.Drawing.Point(50, 302);
            this.Lsv_MatrizDemandantes.Margin = new System.Windows.Forms.Padding(2);
            this.Lsv_MatrizDemandantes.MinimumSize = new System.Drawing.Size(150, 81);
            this.Lsv_MatrizDemandantes.MouseLocation = new System.Drawing.Point(-1, -1);
            this.Lsv_MatrizDemandantes.MouseState = MaterialSkin.MouseState.OUT;
            this.Lsv_MatrizDemandantes.Name = "Lsv_MatrizDemandantes";
            this.Lsv_MatrizDemandantes.OwnerDraw = true;
            this.Lsv_MatrizDemandantes.Scrollable = false;
            this.Lsv_MatrizDemandantes.Size = new System.Drawing.Size(150, 81);
            this.Lsv_MatrizDemandantes.TabIndex = 13;
            this.Lsv_MatrizDemandantes.UseCompatibleStateImageBehavior = false;
            this.Lsv_MatrizDemandantes.View = System.Windows.Forms.View.Details;
            // 
            // Lbl_Ofertantes
            // 
            this.Lbl_Ofertantes.AutoSize = true;
            this.Lbl_Ofertantes.Depth = 0;
            this.Lbl_Ofertantes.Font = new System.Drawing.Font("Roboto", 34F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.Lbl_Ofertantes.FontType = MaterialSkin.MaterialSkinManager.fontType.H4;
            this.Lbl_Ofertantes.Location = new System.Drawing.Point(50, 110);
            this.Lbl_Ofertantes.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.Lbl_Ofertantes.MouseState = MaterialSkin.MouseState.HOVER;
            this.Lbl_Ofertantes.Name = "Lbl_Ofertantes";
            this.Lbl_Ofertantes.Size = new System.Drawing.Size(162, 41);
            this.Lbl_Ofertantes.TabIndex = 14;
            this.Lbl_Ofertantes.Text = "Ofertantes";
            // 
            // Lbl_Demandantes
            // 
            this.Lbl_Demandantes.AutoSize = true;
            this.Lbl_Demandantes.Depth = 0;
            this.Lbl_Demandantes.Font = new System.Drawing.Font("Roboto", 34F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.Lbl_Demandantes.FontType = MaterialSkin.MaterialSkinManager.fontType.H4;
            this.Lbl_Demandantes.Location = new System.Drawing.Point(50, 266);
            this.Lbl_Demandantes.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.Lbl_Demandantes.MouseState = MaterialSkin.MouseState.HOVER;
            this.Lbl_Demandantes.Name = "Lbl_Demandantes";
            this.Lbl_Demandantes.Size = new System.Drawing.Size(213, 41);
            this.Lbl_Demandantes.TabIndex = 15;
            this.Lbl_Demandantes.Text = "Demandantes";
            // 
            // Swth_Editar
            // 
            this.Swth_Editar.AutoSize = true;
            this.Swth_Editar.Depth = 0;
            this.Swth_Editar.Location = new System.Drawing.Point(481, 84);
            this.Swth_Editar.Margin = new System.Windows.Forms.Padding(0);
            this.Swth_Editar.MouseLocation = new System.Drawing.Point(-1, -1);
            this.Swth_Editar.MouseState = MaterialSkin.MouseState.HOVER;
            this.Swth_Editar.Name = "Swth_Editar";
            this.Swth_Editar.Ripple = true;
            this.Swth_Editar.Size = new System.Drawing.Size(99, 37);
            this.Swth_Editar.TabIndex = 17;
            this.Swth_Editar.Text = "Editar";
            this.Swth_Editar.UseVisualStyleBackColor = true;
            this.Swth_Editar.CheckedChanged += new System.EventHandler(this.Swth_Editar_CheckedChanged);
            // 
            // Txt_Alpha
            // 
            this.Txt_Alpha.AnimateReadOnly = false;
            this.Txt_Alpha.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.Txt_Alpha.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.Txt_Alpha.Depth = 0;
            this.Txt_Alpha.Enabled = false;
            this.Txt_Alpha.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.Txt_Alpha.HideSelection = true;
            this.Txt_Alpha.Hint = "α (alpha)";
            this.Txt_Alpha.LeadingIcon = null;
            this.Txt_Alpha.Location = new System.Drawing.Point(374, 179);
            this.Txt_Alpha.Margin = new System.Windows.Forms.Padding(2);
            this.Txt_Alpha.MaxLength = 32767;
            this.Txt_Alpha.MouseState = MaterialSkin.MouseState.OUT;
            this.Txt_Alpha.Name = "Txt_Alpha";
            this.Txt_Alpha.PasswordChar = '\0';
            this.Txt_Alpha.PrefixSuffixText = null;
            this.Txt_Alpha.ReadOnly = false;
            this.Txt_Alpha.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Txt_Alpha.SelectedText = "";
            this.Txt_Alpha.SelectionLength = 0;
            this.Txt_Alpha.SelectionStart = 0;
            this.Txt_Alpha.ShortcutsEnabled = true;
            this.Txt_Alpha.Size = new System.Drawing.Size(92, 48);
            this.Txt_Alpha.TabIndex = 18;
            this.Txt_Alpha.TabStop = false;
            this.Txt_Alpha.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.Txt_Alpha.TrailingIcon = null;
            this.Txt_Alpha.UseSystemPasswordChar = false;
            this.Txt_Alpha.Click += new System.EventHandler(this.Txt_Alpha_Click);
            // 
            // Txt_Beta
            // 
            this.Txt_Beta.AnimateReadOnly = false;
            this.Txt_Beta.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.Txt_Beta.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.Txt_Beta.Depth = 0;
            this.Txt_Beta.Enabled = false;
            this.Txt_Beta.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.Txt_Beta.HideSelection = true;
            this.Txt_Beta.Hint = "β (beta)";
            this.Txt_Beta.LeadingIcon = null;
            this.Txt_Beta.Location = new System.Drawing.Point(374, 231);
            this.Txt_Beta.Margin = new System.Windows.Forms.Padding(2);
            this.Txt_Beta.MaxLength = 32767;
            this.Txt_Beta.MouseState = MaterialSkin.MouseState.OUT;
            this.Txt_Beta.Name = "Txt_Beta";
            this.Txt_Beta.PasswordChar = '\0';
            this.Txt_Beta.PrefixSuffixText = null;
            this.Txt_Beta.ReadOnly = false;
            this.Txt_Beta.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Txt_Beta.SelectedText = "";
            this.Txt_Beta.SelectionLength = 0;
            this.Txt_Beta.SelectionStart = 0;
            this.Txt_Beta.ShortcutsEnabled = true;
            this.Txt_Beta.Size = new System.Drawing.Size(92, 48);
            this.Txt_Beta.TabIndex = 19;
            this.Txt_Beta.TabStop = false;
            this.Txt_Beta.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.Txt_Beta.TrailingIcon = null;
            this.Txt_Beta.UseSystemPasswordChar = false;
            this.Txt_Beta.Click += new System.EventHandler(this.Txt_Beta_Click);
            // 
            // Txt_Delta
            // 
            this.Txt_Delta.AnimateReadOnly = false;
            this.Txt_Delta.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.Txt_Delta.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.Txt_Delta.Depth = 0;
            this.Txt_Delta.Enabled = false;
            this.Txt_Delta.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.Txt_Delta.HideSelection = true;
            this.Txt_Delta.Hint = "δ (delta)";
            this.Txt_Delta.LeadingIcon = null;
            this.Txt_Delta.Location = new System.Drawing.Point(374, 421);
            this.Txt_Delta.Margin = new System.Windows.Forms.Padding(2);
            this.Txt_Delta.MaxLength = 32767;
            this.Txt_Delta.MouseState = MaterialSkin.MouseState.OUT;
            this.Txt_Delta.Name = "Txt_Delta";
            this.Txt_Delta.PasswordChar = '\0';
            this.Txt_Delta.PrefixSuffixText = null;
            this.Txt_Delta.ReadOnly = false;
            this.Txt_Delta.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Txt_Delta.SelectedText = "";
            this.Txt_Delta.SelectionLength = 0;
            this.Txt_Delta.SelectionStart = 0;
            this.Txt_Delta.ShortcutsEnabled = true;
            this.Txt_Delta.Size = new System.Drawing.Size(92, 48);
            this.Txt_Delta.TabIndex = 21;
            this.Txt_Delta.TabStop = false;
            this.Txt_Delta.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.Txt_Delta.TrailingIcon = null;
            this.Txt_Delta.UseSystemPasswordChar = false;
            this.Txt_Delta.Click += new System.EventHandler(this.Txt_Delta_Click);
            // 
            // Txt_Gamma
            // 
            this.Txt_Gamma.AnimateReadOnly = false;
            this.Txt_Gamma.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.Txt_Gamma.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.Txt_Gamma.Depth = 0;
            this.Txt_Gamma.Enabled = false;
            this.Txt_Gamma.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.Txt_Gamma.HideSelection = true;
            this.Txt_Gamma.Hint = "γ (gamma)";
            this.Txt_Gamma.LeadingIcon = null;
            this.Txt_Gamma.Location = new System.Drawing.Point(374, 369);
            this.Txt_Gamma.Margin = new System.Windows.Forms.Padding(2);
            this.Txt_Gamma.MaxLength = 32767;
            this.Txt_Gamma.MouseState = MaterialSkin.MouseState.OUT;
            this.Txt_Gamma.Name = "Txt_Gamma";
            this.Txt_Gamma.PasswordChar = '\0';
            this.Txt_Gamma.PrefixSuffixText = null;
            this.Txt_Gamma.ReadOnly = false;
            this.Txt_Gamma.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Txt_Gamma.SelectedText = "";
            this.Txt_Gamma.SelectionLength = 0;
            this.Txt_Gamma.SelectionStart = 0;
            this.Txt_Gamma.ShortcutsEnabled = true;
            this.Txt_Gamma.Size = new System.Drawing.Size(92, 48);
            this.Txt_Gamma.TabIndex = 20;
            this.Txt_Gamma.TabStop = false;
            this.Txt_Gamma.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.Txt_Gamma.TrailingIcon = null;
            this.Txt_Gamma.UseSystemPasswordChar = false;
            this.Txt_Gamma.Click += new System.EventHandler(this.Txt_Gamma_Click);
            // 
            // Txt_Demanda
            // 
            this.Txt_Demanda.AnimateReadOnly = false;
            this.Txt_Demanda.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.Txt_Demanda.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.Txt_Demanda.Depth = 0;
            this.Txt_Demanda.Enabled = false;
            this.Txt_Demanda.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.Txt_Demanda.HideSelection = true;
            this.Txt_Demanda.Hint = "D (demanda)";
            this.Txt_Demanda.LeadingIcon = null;
            this.Txt_Demanda.Location = new System.Drawing.Point(481, 421);
            this.Txt_Demanda.Margin = new System.Windows.Forms.Padding(2);
            this.Txt_Demanda.MaxLength = 32767;
            this.Txt_Demanda.MouseState = MaterialSkin.MouseState.OUT;
            this.Txt_Demanda.Name = "Txt_Demanda";
            this.Txt_Demanda.PasswordChar = '\0';
            this.Txt_Demanda.PrefixSuffixText = null;
            this.Txt_Demanda.ReadOnly = false;
            this.Txt_Demanda.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Txt_Demanda.SelectedText = "";
            this.Txt_Demanda.SelectionLength = 0;
            this.Txt_Demanda.SelectionStart = 0;
            this.Txt_Demanda.ShortcutsEnabled = true;
            this.Txt_Demanda.Size = new System.Drawing.Size(92, 48);
            this.Txt_Demanda.TabIndex = 25;
            this.Txt_Demanda.TabStop = false;
            this.Txt_Demanda.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.Txt_Demanda.TrailingIcon = null;
            this.Txt_Demanda.UseSystemPasswordChar = false;
            this.Txt_Demanda.Click += new System.EventHandler(this.Txt_Demanda_Click);
            // 
            // Txt_TiempoDemanda
            // 
            this.Txt_TiempoDemanda.AnimateReadOnly = false;
            this.Txt_TiempoDemanda.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.Txt_TiempoDemanda.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.Txt_TiempoDemanda.Depth = 0;
            this.Txt_TiempoDemanda.Enabled = false;
            this.Txt_TiempoDemanda.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.Txt_TiempoDemanda.HideSelection = true;
            this.Txt_TiempoDemanda.Hint = "t (tiempo)";
            this.Txt_TiempoDemanda.LeadingIcon = null;
            this.Txt_TiempoDemanda.Location = new System.Drawing.Point(481, 369);
            this.Txt_TiempoDemanda.Margin = new System.Windows.Forms.Padding(2);
            this.Txt_TiempoDemanda.MaxLength = 32767;
            this.Txt_TiempoDemanda.MouseState = MaterialSkin.MouseState.OUT;
            this.Txt_TiempoDemanda.Name = "Txt_TiempoDemanda";
            this.Txt_TiempoDemanda.PasswordChar = '\0';
            this.Txt_TiempoDemanda.PrefixSuffixText = null;
            this.Txt_TiempoDemanda.ReadOnly = false;
            this.Txt_TiempoDemanda.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Txt_TiempoDemanda.SelectedText = "";
            this.Txt_TiempoDemanda.SelectionLength = 0;
            this.Txt_TiempoDemanda.SelectionStart = 0;
            this.Txt_TiempoDemanda.ShortcutsEnabled = true;
            this.Txt_TiempoDemanda.Size = new System.Drawing.Size(92, 48);
            this.Txt_TiempoDemanda.TabIndex = 24;
            this.Txt_TiempoDemanda.TabStop = false;
            this.Txt_TiempoDemanda.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.Txt_TiempoDemanda.TrailingIcon = null;
            this.Txt_TiempoDemanda.UseSystemPasswordChar = false;
            this.Txt_TiempoDemanda.Click += new System.EventHandler(this.Txt_TiempoDemanda_Click);
            // 
            // Txt_TiempoOferta
            // 
            this.Txt_TiempoOferta.AnimateReadOnly = false;
            this.Txt_TiempoOferta.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.Txt_TiempoOferta.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.Txt_TiempoOferta.Depth = 0;
            this.Txt_TiempoOferta.Enabled = false;
            this.Txt_TiempoOferta.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.Txt_TiempoOferta.HideSelection = true;
            this.Txt_TiempoOferta.Hint = "t (tiempo)";
            this.Txt_TiempoOferta.LeadingIcon = null;
            this.Txt_TiempoOferta.Location = new System.Drawing.Point(481, 231);
            this.Txt_TiempoOferta.Margin = new System.Windows.Forms.Padding(2);
            this.Txt_TiempoOferta.MaxLength = 32767;
            this.Txt_TiempoOferta.MouseState = MaterialSkin.MouseState.OUT;
            this.Txt_TiempoOferta.Name = "Txt_TiempoOferta";
            this.Txt_TiempoOferta.PasswordChar = '\0';
            this.Txt_TiempoOferta.PrefixSuffixText = null;
            this.Txt_TiempoOferta.ReadOnly = false;
            this.Txt_TiempoOferta.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Txt_TiempoOferta.SelectedText = "";
            this.Txt_TiempoOferta.SelectionLength = 0;
            this.Txt_TiempoOferta.SelectionStart = 0;
            this.Txt_TiempoOferta.ShortcutsEnabled = true;
            this.Txt_TiempoOferta.Size = new System.Drawing.Size(92, 48);
            this.Txt_TiempoOferta.TabIndex = 23;
            this.Txt_TiempoOferta.TabStop = false;
            this.Txt_TiempoOferta.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.Txt_TiempoOferta.TrailingIcon = null;
            this.Txt_TiempoOferta.UseSystemPasswordChar = false;
            this.Txt_TiempoOferta.Click += new System.EventHandler(this.Txt_TiempoOferta_Click);
            // 
            // Txt_Oferta
            // 
            this.Txt_Oferta.AnimateReadOnly = false;
            this.Txt_Oferta.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.Txt_Oferta.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
            this.Txt_Oferta.Depth = 0;
            this.Txt_Oferta.Enabled = false;
            this.Txt_Oferta.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.Txt_Oferta.HideSelection = true;
            this.Txt_Oferta.Hint = "O (oferta)";
            this.Txt_Oferta.LeadingIcon = null;
            this.Txt_Oferta.Location = new System.Drawing.Point(481, 179);
            this.Txt_Oferta.Margin = new System.Windows.Forms.Padding(2);
            this.Txt_Oferta.MaxLength = 32767;
            this.Txt_Oferta.MouseState = MaterialSkin.MouseState.OUT;
            this.Txt_Oferta.Name = "Txt_Oferta";
            this.Txt_Oferta.PasswordChar = '\0';
            this.Txt_Oferta.PrefixSuffixText = null;
            this.Txt_Oferta.ReadOnly = false;
            this.Txt_Oferta.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Txt_Oferta.SelectedText = "";
            this.Txt_Oferta.SelectionLength = 0;
            this.Txt_Oferta.SelectionStart = 0;
            this.Txt_Oferta.ShortcutsEnabled = true;
            this.Txt_Oferta.Size = new System.Drawing.Size(92, 48);
            this.Txt_Oferta.TabIndex = 22;
            this.Txt_Oferta.TabStop = false;
            this.Txt_Oferta.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.Txt_Oferta.TrailingIcon = null;
            this.Txt_Oferta.UseSystemPasswordChar = false;
            this.Txt_Oferta.Click += new System.EventHandler(this.Txt_Oferta_Click);
            // 
            // Btn_Comparar
            // 
            this.Btn_Comparar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.Btn_Comparar.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.Btn_Comparar.Depth = 0;
            this.Btn_Comparar.Enabled = false;
            this.Btn_Comparar.HighEmphasis = true;
            this.Btn_Comparar.Icon = null;
            this.Btn_Comparar.Location = new System.Drawing.Point(349, 286);
            this.Btn_Comparar.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.Btn_Comparar.MouseState = MaterialSkin.MouseState.HOVER;
            this.Btn_Comparar.Name = "Btn_Comparar";
            this.Btn_Comparar.NoAccentTextColor = System.Drawing.Color.Empty;
            this.Btn_Comparar.Size = new System.Drawing.Size(101, 36);
            this.Btn_Comparar.TabIndex = 26;
            this.Btn_Comparar.Text = "Comparar";
            this.Btn_Comparar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.Btn_Comparar.UseAccentColor = false;
            this.Btn_Comparar.UseVisualStyleBackColor = true;
            this.Btn_Comparar.Click += new System.EventHandler(this.Btn_Comparar_Click);
            // 
            // Btn_Generar
            // 
            this.Btn_Generar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.Btn_Generar.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.Btn_Generar.Depth = 0;
            this.Btn_Generar.HighEmphasis = true;
            this.Btn_Generar.Icon = global::WindowsFormsApp1.Properties.Resources.icons8_plus_32;
            this.Btn_Generar.Location = new System.Drawing.Point(349, 84);
            this.Btn_Generar.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.Btn_Generar.MouseState = MaterialSkin.MouseState.HOVER;
            this.Btn_Generar.Name = "Btn_Generar";
            this.Btn_Generar.NoAccentTextColor = System.Drawing.Color.Empty;
            this.Btn_Generar.Size = new System.Drawing.Size(115, 36);
            this.Btn_Generar.TabIndex = 16;
            this.Btn_Generar.Text = "Generar";
            this.Btn_Generar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.Btn_Generar.UseAccentColor = false;
            this.Btn_Generar.UseVisualStyleBackColor = true;
            this.Btn_Generar.Click += new System.EventHandler(this.Btn_Generar_Click);
            // 
            // Cbo_Demandantes
            // 
            this.Cbo_Demandantes.AutoResize = false;
            this.Cbo_Demandantes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.Cbo_Demandantes.Depth = 0;
            this.Cbo_Demandantes.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.Cbo_Demandantes.DropDownHeight = 174;
            this.Cbo_Demandantes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.Cbo_Demandantes.DropDownWidth = 121;
            this.Cbo_Demandantes.Enabled = false;
            this.Cbo_Demandantes.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.Cbo_Demandantes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.Cbo_Demandantes.FormattingEnabled = true;
            this.Cbo_Demandantes.Hint = "Demandantes";
            this.Cbo_Demandantes.IntegralHeight = false;
            this.Cbo_Demandantes.ItemHeight = 43;
            this.Cbo_Demandantes.Items.AddRange(new object[] {
            "Santa Cruz",
            "Sucre",
            "Oruro"});
            this.Cbo_Demandantes.Location = new System.Drawing.Point(349, 321);
            this.Cbo_Demandantes.MaxDropDownItems = 4;
            this.Cbo_Demandantes.MouseState = MaterialSkin.MouseState.OUT;
            this.Cbo_Demandantes.Name = "Cbo_Demandantes";
            this.Cbo_Demandantes.Size = new System.Drawing.Size(231, 49);
            this.Cbo_Demandantes.StartIndex = 0;
            this.Cbo_Demandantes.TabIndex = 28;
            this.Cbo_Demandantes.SelectedIndexChanged += new System.EventHandler(this.Cbo_Demandantes_SelectedIndexChanged);
            // 
            // Cbo_Ofertantes
            // 
            this.Cbo_Ofertantes.AutoResize = false;
            this.Cbo_Ofertantes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.Cbo_Ofertantes.Depth = 0;
            this.Cbo_Ofertantes.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.Cbo_Ofertantes.DropDownHeight = 174;
            this.Cbo_Ofertantes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.Cbo_Ofertantes.DropDownWidth = 121;
            this.Cbo_Ofertantes.Enabled = false;
            this.Cbo_Ofertantes.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.Cbo_Ofertantes.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.Cbo_Ofertantes.FormattingEnabled = true;
            this.Cbo_Ofertantes.Hint = "Ofertantes";
            this.Cbo_Ofertantes.IntegralHeight = false;
            this.Cbo_Ofertantes.ItemHeight = 43;
            this.Cbo_Ofertantes.Items.AddRange(new object[] {
            "Cochabamba",
            "La Paz",
            "Tarija"});
            this.Cbo_Ofertantes.Location = new System.Drawing.Point(349, 124);
            this.Cbo_Ofertantes.MaxDropDownItems = 4;
            this.Cbo_Ofertantes.MouseState = MaterialSkin.MouseState.OUT;
            this.Cbo_Ofertantes.Name = "Cbo_Ofertantes";
            this.Cbo_Ofertantes.Size = new System.Drawing.Size(231, 49);
            this.Cbo_Ofertantes.StartIndex = 0;
            this.Cbo_Ofertantes.TabIndex = 29;
            this.Cbo_Ofertantes.SelectedIndexChanged += new System.EventHandler(this.Cbo_Ofertantes_SelectedIndexChanged);
            // 
            // UC_MatrizXij
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.Cbo_Ofertantes);
            this.Controls.Add(this.Cbo_Demandantes);
            this.Controls.Add(this.Btn_Comparar);
            this.Controls.Add(this.Txt_Demanda);
            this.Controls.Add(this.Txt_TiempoDemanda);
            this.Controls.Add(this.Txt_TiempoOferta);
            this.Controls.Add(this.Txt_Oferta);
            this.Controls.Add(this.Txt_Delta);
            this.Controls.Add(this.Txt_Gamma);
            this.Controls.Add(this.Txt_Beta);
            this.Controls.Add(this.Txt_Alpha);
            this.Controls.Add(this.Swth_Editar);
            this.Controls.Add(this.Btn_Generar);
            this.Controls.Add(this.Lbl_Demandantes);
            this.Controls.Add(this.Lbl_Ofertantes);
            this.Controls.Add(this.Lsv_MatrizDemandantes);
            this.Controls.Add(this.Lsv_MatrizOfertantes);
            this.Controls.Add(this.Lbl_Nombre);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "UC_MatrizXij";
            this.Size = new System.Drawing.Size(627, 470);
            this.Load += new System.EventHandler(this.UC_MatrizXij_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private MaterialSkin.Controls.MaterialLabel Lbl_Nombre;
        private MaterialSkin.Controls.MaterialListView Lsv_MatrizOfertantes;
        private MaterialSkin.Controls.MaterialListView Lsv_MatrizDemandantes;
        private MaterialSkin.Controls.MaterialLabel Lbl_Ofertantes;
        private MaterialSkin.Controls.MaterialLabel Lbl_Demandantes;
        private MaterialSkin.Controls.MaterialButton Btn_Generar;
        private MaterialSkin.Controls.MaterialSwitch Swth_Editar;
        private MaterialSkin.Controls.MaterialTextBox2 Txt_Alpha;
        private MaterialSkin.Controls.MaterialTextBox2 Txt_Beta;
        private MaterialSkin.Controls.MaterialTextBox2 Txt_Delta;
        private MaterialSkin.Controls.MaterialTextBox2 Txt_Gamma;
        private MaterialSkin.Controls.MaterialTextBox2 Txt_Demanda;
        private MaterialSkin.Controls.MaterialTextBox2 Txt_TiempoDemanda;
        private MaterialSkin.Controls.MaterialTextBox2 Txt_TiempoOferta;
        private MaterialSkin.Controls.MaterialTextBox2 Txt_Oferta;
        private MaterialSkin.Controls.MaterialButton Btn_Comparar;
        private MaterialSkin.Controls.MaterialComboBox Cbo_Demandantes;
        private MaterialSkin.Controls.MaterialComboBox Cbo_Ofertantes;
    }
}
