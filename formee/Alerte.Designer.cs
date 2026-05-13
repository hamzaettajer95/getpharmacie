namespace Getpharmacie.formee
{
    partial class Alerte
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
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btn_verifier = new Guna.UI2.WinForms.Guna2Button();
            this.btn_vu = new Guna.UI2.WinForms.Guna2Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(12, 12);
            this.dataGridView1.MultiSelect = false;
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(639, 592);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellDoubleClick);
            this.dataGridView1.DoubleClick += new System.EventHandler(this.dataGridView1_DoubleClick);
            // 
            // btn_verifier
            // 
            this.btn_verifier.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_verifier.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_verifier.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_verifier.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_verifier.Font = new System.Drawing.Font("Segoe UI Semibold", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_verifier.ForeColor = System.Drawing.Color.White;
            this.btn_verifier.Image = global::Getpharmacie.Properties.Resources.edit1;
            this.btn_verifier.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btn_verifier.ImageSize = new System.Drawing.Size(30, 30);
            this.btn_verifier.Location = new System.Drawing.Point(396, 638);
            this.btn_verifier.Name = "btn_verifier";
            this.btn_verifier.Size = new System.Drawing.Size(180, 45);
            this.btn_verifier.TabIndex = 2;
            this.btn_verifier.Text = "Vérifier";
            this.btn_verifier.Click += new System.EventHandler(this.btn_verifier_Click);
            // 
            // btn_vu
            // 
            this.btn_vu.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_vu.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_vu.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_vu.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_vu.Font = new System.Drawing.Font("Segoe UI Semibold", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_vu.ForeColor = System.Drawing.Color.White;
            this.btn_vu.Image = global::Getpharmacie.Properties.Resources.shield;
            this.btn_vu.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btn_vu.ImageSize = new System.Drawing.Size(30, 30);
            this.btn_vu.Location = new System.Drawing.Point(90, 638);
            this.btn_vu.Name = "btn_vu";
            this.btn_vu.Size = new System.Drawing.Size(180, 45);
            this.btn_vu.TabIndex = 1;
            this.btn_vu.Text = "VU";
            this.btn_vu.Click += new System.EventHandler(this.btn_vu_Click);
            // 
            // Alerte
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(663, 702);
            this.Controls.Add(this.btn_verifier);
            this.Controls.Add(this.btn_vu);
            this.Controls.Add(this.dataGridView1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Alerte";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Alerte";
            this.Load += new System.EventHandler(this.Alerte_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private Guna.UI2.WinForms.Guna2Button btn_vu;
        private Guna.UI2.WinForms.Guna2Button btn_verifier;
    }
}