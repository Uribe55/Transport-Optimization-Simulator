namespace WindowsFormsApp1
{
    partial class UC_Graficas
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
            this.Fpl_Ofertantes = new ScottPlot.WinForms.FormsPlot();
            this.Fpl_Demandantes = new ScottPlot.WinForms.FormsPlot();
            this.Cbo_Ofertantes = new MaterialSkin.Controls.MaterialComboBox();
            this.Cbo_Demandantes = new MaterialSkin.Controls.MaterialComboBox();
            this.SuspendLayout();
            // 
            // Lbl_Nombre
            // 
            this.Lbl_Nombre.AutoSize = true;
            this.Lbl_Nombre.Depth = 0;
            this.Lbl_Nombre.Font = new System.Drawing.Font("Roboto", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.Lbl_Nombre.FontType = MaterialSkin.MaterialSkinManager.fontType.H3;
            this.Lbl_Nombre.Location = new System.Drawing.Point(232, 50);
            this.Lbl_Nombre.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.Lbl_Nombre.MouseState = MaterialSkin.MouseState.HOVER;
            this.Lbl_Nombre.Name = "Lbl_Nombre";
            this.Lbl_Nombre.Size = new System.Drawing.Size(181, 58);
            this.Lbl_Nombre.TabIndex = 20;
            this.Lbl_Nombre.Text = "Graficas";
            // 
            // Fpl_Ofertantes
            // 
            this.Fpl_Ofertantes.DisplayScale = 0F;
            this.Fpl_Ofertantes.Location = new System.Drawing.Point(16, 150);
            this.Fpl_Ofertantes.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Fpl_Ofertantes.Name = "Fpl_Ofertantes";
            this.Fpl_Ofertantes.Size = new System.Drawing.Size(278, 270);
            this.Fpl_Ofertantes.TabIndex = 21;
            // 
            // Fpl_Demandantes
            // 
            this.Fpl_Demandantes.DisplayScale = 0F;
            this.Fpl_Demandantes.Location = new System.Drawing.Point(308, 150);
            this.Fpl_Demandantes.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Fpl_Demandantes.Name = "Fpl_Demandantes";
            this.Fpl_Demandantes.Size = new System.Drawing.Size(278, 270);
            this.Fpl_Demandantes.TabIndex = 22;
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
            this.Cbo_Ofertantes.Location = new System.Drawing.Point(16, 105);
            this.Cbo_Ofertantes.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Cbo_Ofertantes.MaxDropDownItems = 4;
            this.Cbo_Ofertantes.MouseState = MaterialSkin.MouseState.OUT;
            this.Cbo_Ofertantes.Name = "Cbo_Ofertantes";
            this.Cbo_Ofertantes.Size = new System.Drawing.Size(278, 49);
            this.Cbo_Ofertantes.StartIndex = 0;
            this.Cbo_Ofertantes.TabIndex = 23;
            this.Cbo_Ofertantes.SelectedIndexChanged += new System.EventHandler(this.Cbo_Ofertantes_SelectedIndexChanged);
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
            this.Cbo_Demandantes.Location = new System.Drawing.Point(308, 105);
            this.Cbo_Demandantes.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Cbo_Demandantes.MaxDropDownItems = 4;
            this.Cbo_Demandantes.MouseState = MaterialSkin.MouseState.OUT;
            this.Cbo_Demandantes.Name = "Cbo_Demandantes";
            this.Cbo_Demandantes.Size = new System.Drawing.Size(278, 49);
            this.Cbo_Demandantes.StartIndex = 0;
            this.Cbo_Demandantes.TabIndex = 24;
            this.Cbo_Demandantes.SelectedIndexChanged += new System.EventHandler(this.Cbo_Demandantes_SelectedIndexChanged);
            // 
            // UC_Graficas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.Cbo_Demandantes);
            this.Controls.Add(this.Cbo_Ofertantes);
            this.Controls.Add(this.Fpl_Demandantes);
            this.Controls.Add(this.Fpl_Ofertantes);
            this.Controls.Add(this.Lbl_Nombre);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "UC_Graficas";
            this.Size = new System.Drawing.Size(600, 470);
            this.Load += new System.EventHandler(this.UC_Graficas_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private MaterialSkin.Controls.MaterialLabel Lbl_Nombre;
        private ScottPlot.WinForms.FormsPlot Fpl_Ofertantes;
        private ScottPlot.WinForms.FormsPlot Fpl_Demandantes;
        private MaterialSkin.Controls.MaterialComboBox Cbo_Ofertantes;
        private MaterialSkin.Controls.MaterialComboBox Cbo_Demandantes;
    }
}
