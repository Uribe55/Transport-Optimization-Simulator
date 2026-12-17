namespace WindowsFormsApp1
{
    partial class UC_Seleccion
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
            this.Cbo_Seleccion = new MaterialSkin.Controls.MaterialComboBox();
            this.Pic_Transporte = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.Pic_Transporte)).BeginInit();
            this.SuspendLayout();
            // 
            // Lbl_Nombre
            // 
            this.Lbl_Nombre.AutoSize = true;
            this.Lbl_Nombre.Depth = 0;
            this.Lbl_Nombre.Font = new System.Drawing.Font("Roboto", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.Lbl_Nombre.FontType = MaterialSkin.MaterialSkinManager.fontType.H3;
            this.Lbl_Nombre.Location = new System.Drawing.Point(166, 82);
            this.Lbl_Nombre.MouseState = MaterialSkin.MouseState.HOVER;
            this.Lbl_Nombre.Name = "Lbl_Nombre";
            this.Lbl_Nombre.Size = new System.Drawing.Size(457, 58);
            this.Lbl_Nombre.TabIndex = 10;
            this.Lbl_Nombre.Text = "Modelo de transporte";
            // 
            // Cbo_Seleccion
            // 
            this.Cbo_Seleccion.AutoResize = false;
            this.Cbo_Seleccion.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.Cbo_Seleccion.Depth = 0;
            this.Cbo_Seleccion.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.Cbo_Seleccion.DropDownHeight = 174;
            this.Cbo_Seleccion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.Cbo_Seleccion.DropDownWidth = 121;
            this.Cbo_Seleccion.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.Cbo_Seleccion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.Cbo_Seleccion.FormattingEnabled = true;
            this.Cbo_Seleccion.Hint = "Seleccione por favor";
            this.Cbo_Seleccion.IntegralHeight = false;
            this.Cbo_Seleccion.ItemHeight = 43;
            this.Cbo_Seleccion.Items.AddRange(new object[] {
            "Tiempo de Transporte",
            "Costo de Transporte",
            "Distancia de Transporte"});
            this.Cbo_Seleccion.Location = new System.Drawing.Point(197, 408);
            this.Cbo_Seleccion.MaxDropDownItems = 4;
            this.Cbo_Seleccion.MouseState = MaterialSkin.MouseState.OUT;
            this.Cbo_Seleccion.Name = "Cbo_Seleccion";
            this.Cbo_Seleccion.Size = new System.Drawing.Size(400, 49);
            this.Cbo_Seleccion.StartIndex = 0;
            this.Cbo_Seleccion.TabIndex = 11;
            // 
            // Pic_Transporte
            // 
            this.Pic_Transporte.Image = global::WindowsFormsApp1.Properties.Resources.Image_Slection_;
            this.Pic_Transporte.Location = new System.Drawing.Point(197, 147);
            this.Pic_Transporte.Name = "Pic_Transporte";
            this.Pic_Transporte.Size = new System.Drawing.Size(400, 250);
            this.Pic_Transporte.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.Pic_Transporte.TabIndex = 12;
            this.Pic_Transporte.TabStop = false;
            // 
            // UC_Seleccion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.Lbl_Nombre);
            this.Controls.Add(this.Pic_Transporte);
            this.Controls.Add(this.Cbo_Seleccion);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "UC_Seleccion";
            this.Size = new System.Drawing.Size(800, 578);
            ((System.ComponentModel.ISupportInitialize)(this.Pic_Transporte)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private MaterialSkin.Controls.MaterialLabel Lbl_Nombre;
        private MaterialSkin.Controls.MaterialComboBox Cbo_Seleccion;
        private System.Windows.Forms.PictureBox Pic_Transporte;
    }
}
