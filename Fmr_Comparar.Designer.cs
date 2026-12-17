namespace WindowsFormsApp1
{
    partial class Fmr_Comparar
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.Lst_Anterior = new MaterialSkin.Controls.MaterialListBox();
            this.Lst_Actual = new MaterialSkin.Controls.MaterialListBox();
            this.Lbl_Anterior = new MaterialSkin.Controls.MaterialLabel();
            this.Lbl_Actual = new MaterialSkin.Controls.MaterialLabel();
            this.SuspendLayout();
            // 
            // Lst_Anterior
            // 
            this.Lst_Anterior.BackColor = System.Drawing.Color.White;
            this.Lst_Anterior.BorderColor = System.Drawing.Color.LightGray;
            this.Lst_Anterior.Depth = 0;
            this.Lst_Anterior.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.Lst_Anterior.Location = new System.Drawing.Point(31, 98);
            this.Lst_Anterior.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Lst_Anterior.MouseState = MaterialSkin.MouseState.HOVER;
            this.Lst_Anterior.Name = "Lst_Anterior";
            this.Lst_Anterior.SelectedIndex = -1;
            this.Lst_Anterior.SelectedItem = null;
            this.Lst_Anterior.Size = new System.Drawing.Size(223, 241);
            this.Lst_Anterior.TabIndex = 0;
            // 
            // Lst_Actual
            // 
            this.Lst_Actual.BackColor = System.Drawing.Color.White;
            this.Lst_Actual.BorderColor = System.Drawing.Color.LightGray;
            this.Lst_Actual.Depth = 0;
            this.Lst_Actual.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.Lst_Actual.Location = new System.Drawing.Point(279, 98);
            this.Lst_Actual.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Lst_Actual.MouseState = MaterialSkin.MouseState.HOVER;
            this.Lst_Actual.Name = "Lst_Actual";
            this.Lst_Actual.SelectedIndex = -1;
            this.Lst_Actual.SelectedItem = null;
            this.Lst_Actual.Size = new System.Drawing.Size(236, 241);
            this.Lst_Actual.TabIndex = 1;
            // 
            // Lbl_Anterior
            // 
            this.Lbl_Anterior.AutoSize = true;
            this.Lbl_Anterior.Depth = 0;
            this.Lbl_Anterior.Font = new System.Drawing.Font("Roboto", 34F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.Lbl_Anterior.FontType = MaterialSkin.MaterialSkinManager.fontType.H4;
            this.Lbl_Anterior.Location = new System.Drawing.Point(82, 49);
            this.Lbl_Anterior.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.Lbl_Anterior.MouseState = MaterialSkin.MouseState.HOVER;
            this.Lbl_Anterior.Name = "Lbl_Anterior";
            this.Lbl_Anterior.Size = new System.Drawing.Size(122, 41);
            this.Lbl_Anterior.TabIndex = 2;
            this.Lbl_Anterior.Text = "Anterior";
            // 
            // Lbl_Actual
            // 
            this.Lbl_Actual.AutoSize = true;
            this.Lbl_Actual.Depth = 0;
            this.Lbl_Actual.Font = new System.Drawing.Font("Roboto", 34F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.Lbl_Actual.FontType = MaterialSkin.MaterialSkinManager.fontType.H4;
            this.Lbl_Actual.Location = new System.Drawing.Point(347, 49);
            this.Lbl_Actual.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.Lbl_Actual.MouseState = MaterialSkin.MouseState.HOVER;
            this.Lbl_Actual.Name = "Lbl_Actual";
            this.Lbl_Actual.Size = new System.Drawing.Size(98, 41);
            this.Lbl_Actual.TabIndex = 3;
            this.Lbl_Actual.Text = "Actual";
            // 
            // Fmr_Comparar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(555, 366);
            this.Controls.Add(this.Lbl_Actual);
            this.Controls.Add(this.Lbl_Anterior);
            this.Controls.Add(this.Lst_Actual);
            this.Controls.Add(this.Lst_Anterior);
            this.FormStyle = MaterialSkin.Controls.MaterialForm.FormStyles.ActionBar_None;
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "Fmr_Comparar";
            this.Padding = new System.Windows.Forms.Padding(2, 20, 2, 2);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Fmr_Comparar";
            this.Load += new System.EventHandler(this.Fmr_Comparar_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private MaterialSkin.Controls.MaterialListBox Lst_Anterior;
        private MaterialSkin.Controls.MaterialListBox Lst_Actual;
        private MaterialSkin.Controls.MaterialLabel Lbl_Anterior;
        private MaterialSkin.Controls.MaterialLabel Lbl_Actual;
    }
}