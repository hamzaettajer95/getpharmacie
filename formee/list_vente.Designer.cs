namespace Getpharmacie.formee
{
    partial class list_vente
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
            this.btn_annule = new Guna.UI2.WinForms.Guna2Button();
            this.chk_annulee = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(12, 12);
            this.dataGridView1.MultiSelect = false;
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(1094, 589);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.RowPrePaint += new System.Windows.Forms.DataGridViewRowPrePaintEventHandler(this.dataGridView1_RowPrePaint);
            // 
            // btn_annule
            // 
            this.btn_annule.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_annule.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_annule.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_annule.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_annule.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_annule.ForeColor = System.Drawing.Color.White;
            this.btn_annule.Image = global::Getpharmacie.Properties.Resources.close;
            this.btn_annule.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btn_annule.ImageSize = new System.Drawing.Size(40, 40);
            this.btn_annule.Location = new System.Drawing.Point(605, 628);
            this.btn_annule.Name = "btn_annule";
            this.btn_annule.Size = new System.Drawing.Size(249, 69);
            this.btn_annule.TabIndex = 2;
            this.btn_annule.Text = "Annuller Vente";
            this.btn_annule.TextOffset = new System.Drawing.Point(10, 0);
            this.btn_annule.Click += new System.EventHandler(this.btn_annule_Click);
            // 
            // chk_annulee
            // 
            this.chk_annulee.AutoSize = true;
            this.chk_annulee.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chk_annulee.Location = new System.Drawing.Point(886, 643);
            this.chk_annulee.Name = "chk_annulee";
            this.chk_annulee.Size = new System.Drawing.Size(216, 32);
            this.chk_annulee.TabIndex = 3;
            this.chk_annulee.Text = "Afficher les annuller";
            this.chk_annulee.UseVisualStyleBackColor = true;
            this.chk_annulee.CheckedChanged += new System.EventHandler(this.chk_annulee_CheckedChanged);
            // 
            // list_vente
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1114, 709);
            this.Controls.Add(this.chk_annulee);
            this.Controls.Add(this.btn_annule);
            this.Controls.Add(this.dataGridView1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "list_vente";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "list_vente";
            this.Load += new System.EventHandler(this.list_vente_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private Guna.UI2.WinForms.Guna2Button btn_annule;
        private System.Windows.Forms.CheckBox chk_annulee;
    }
}