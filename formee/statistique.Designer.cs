namespace Getpharmacie.formee
{
    partial class statistique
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.DataGridView_depence = new Guna.UI2.WinForms.Guna2DataGridView();
            this.cbx_1 = new Guna.UI2.WinForms.Guna2ComboBox();
            this.cbx_2 = new Guna.UI2.WinForms.Guna2ComboBox();
            this.DataGridView_recette = new Guna.UI2.WinForms.Guna2DataGridView();
            this.btn_filtre_1 = new Guna.UI2.WinForms.Guna2Button();
            this.btn_imprimer_depence = new Guna.UI2.WinForms.Guna2Button();
            this.btn_chart = new Guna.UI2.WinForms.Guna2Button();
            this.btn_totale = new Guna.UI2.WinForms.Guna2Button();
            this.btn_excel = new Guna.UI2.WinForms.Guna2Button();
            this.btn_imp_recette = new Guna.UI2.WinForms.Guna2Button();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DataGridView_depence)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.DataGridView_recette)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.DataGridView_depence);
            this.groupBox1.Location = new System.Drawing.Point(12, 63);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(603, 526);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Dépence";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.DataGridView_recette);
            this.groupBox2.Location = new System.Drawing.Point(680, 63);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(603, 526);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Recette";
            // 
            // DataGridView_depence
            // 
            this.DataGridView_depence.AllowUserToAddRows = false;
            this.DataGridView_depence.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            this.DataGridView_depence.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.DataGridView_depence.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.DataGridView_depence.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.DataGridView_depence.DefaultCellStyle = dataGridViewCellStyle3;
            this.DataGridView_depence.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.DataGridView_depence.Location = new System.Drawing.Point(6, 21);
            this.DataGridView_depence.Name = "DataGridView_depence";
            this.DataGridView_depence.ReadOnly = true;
            this.DataGridView_depence.RowHeadersVisible = false;
            this.DataGridView_depence.RowHeadersWidth = 51;
            this.DataGridView_depence.RowTemplate.Height = 24;
            this.DataGridView_depence.Size = new System.Drawing.Size(591, 494);
            this.DataGridView_depence.TabIndex = 0;
            this.DataGridView_depence.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.DataGridView_depence.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.DataGridView_depence.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.DataGridView_depence.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.DataGridView_depence.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.DataGridView_depence.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.DataGridView_depence.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.DataGridView_depence.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.DataGridView_depence.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.DataGridView_depence.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DataGridView_depence.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.DataGridView_depence.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DataGridView_depence.ThemeStyle.HeaderStyle.Height = 4;
            this.DataGridView_depence.ThemeStyle.ReadOnly = true;
            this.DataGridView_depence.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            this.DataGridView_depence.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.DataGridView_depence.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DataGridView_depence.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.DataGridView_depence.ThemeStyle.RowsStyle.Height = 24;
            this.DataGridView_depence.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.DataGridView_depence.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            // 
            // cbx_1
            // 
            this.cbx_1.BackColor = System.Drawing.Color.Transparent;
            this.cbx_1.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbx_1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbx_1.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cbx_1.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cbx_1.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cbx_1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cbx_1.ItemHeight = 30;
            this.cbx_1.Location = new System.Drawing.Point(308, 12);
            this.cbx_1.Name = "cbx_1";
            this.cbx_1.Size = new System.Drawing.Size(145, 36);
            this.cbx_1.TabIndex = 1;
            // 
            // cbx_2
            // 
            this.cbx_2.BackColor = System.Drawing.Color.Transparent;
            this.cbx_2.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbx_2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbx_2.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cbx_2.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cbx_2.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cbx_2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cbx_2.ItemHeight = 30;
            this.cbx_2.Location = new System.Drawing.Point(497, 12);
            this.cbx_2.Name = "cbx_2";
            this.cbx_2.Size = new System.Drawing.Size(145, 36);
            this.cbx_2.TabIndex = 2;
            // 
            // DataGridView_recette
            // 
            this.DataGridView_recette.AllowUserToAddRows = false;
            this.DataGridView_recette.AllowUserToDeleteRows = false;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.White;
            this.DataGridView_recette.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.DataGridView_recette.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.DataGridView_recette.ColumnHeadersHeight = 4;
            this.DataGridView_recette.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.DataGridView_recette.DefaultCellStyle = dataGridViewCellStyle6;
            this.DataGridView_recette.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.DataGridView_recette.Location = new System.Drawing.Point(6, 21);
            this.DataGridView_recette.Name = "DataGridView_recette";
            this.DataGridView_recette.ReadOnly = true;
            this.DataGridView_recette.RowHeadersVisible = false;
            this.DataGridView_recette.RowHeadersWidth = 51;
            this.DataGridView_recette.RowTemplate.Height = 24;
            this.DataGridView_recette.Size = new System.Drawing.Size(591, 494);
            this.DataGridView_recette.TabIndex = 3;
            this.DataGridView_recette.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.DataGridView_recette.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.DataGridView_recette.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.DataGridView_recette.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.DataGridView_recette.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.DataGridView_recette.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.DataGridView_recette.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.DataGridView_recette.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.DataGridView_recette.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.DataGridView_recette.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DataGridView_recette.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.DataGridView_recette.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            this.DataGridView_recette.ThemeStyle.HeaderStyle.Height = 4;
            this.DataGridView_recette.ThemeStyle.ReadOnly = true;
            this.DataGridView_recette.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            this.DataGridView_recette.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.DataGridView_recette.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DataGridView_recette.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            this.DataGridView_recette.ThemeStyle.RowsStyle.Height = 24;
            this.DataGridView_recette.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.DataGridView_recette.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            // 
            // btn_filtre_1
            // 
            this.btn_filtre_1.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_filtre_1.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_filtre_1.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_filtre_1.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_filtre_1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btn_filtre_1.ForeColor = System.Drawing.Color.White;
            this.btn_filtre_1.Location = new System.Drawing.Point(663, 12);
            this.btn_filtre_1.Name = "btn_filtre_1";
            this.btn_filtre_1.Size = new System.Drawing.Size(150, 36);
            this.btn_filtre_1.TabIndex = 3;
            this.btn_filtre_1.Text = "guna2Button1";
            // 
            // btn_imprimer_depence
            // 
            this.btn_imprimer_depence.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_imprimer_depence.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_imprimer_depence.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_imprimer_depence.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_imprimer_depence.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btn_imprimer_depence.ForeColor = System.Drawing.Color.White;
            this.btn_imprimer_depence.Location = new System.Drawing.Point(15, 644);
            this.btn_imprimer_depence.Name = "btn_imprimer_depence";
            this.btn_imprimer_depence.Size = new System.Drawing.Size(180, 45);
            this.btn_imprimer_depence.TabIndex = 2;
            this.btn_imprimer_depence.Text = "Imprimer depence";
            // 
            // btn_chart
            // 
            this.btn_chart.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_chart.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_chart.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_chart.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_chart.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btn_chart.ForeColor = System.Drawing.Color.White;
            this.btn_chart.Location = new System.Drawing.Point(280, 644);
            this.btn_chart.Name = "btn_chart";
            this.btn_chart.Size = new System.Drawing.Size(180, 45);
            this.btn_chart.TabIndex = 4;
            this.btn_chart.Text = "Chart";
            // 
            // btn_totale
            // 
            this.btn_totale.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_totale.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_totale.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_totale.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_totale.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btn_totale.ForeColor = System.Drawing.Color.White;
            this.btn_totale.Location = new System.Drawing.Point(545, 644);
            this.btn_totale.Name = "btn_totale";
            this.btn_totale.Size = new System.Drawing.Size(180, 45);
            this.btn_totale.TabIndex = 5;
            this.btn_totale.Text = "Totale";
            // 
            // btn_excel
            // 
            this.btn_excel.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_excel.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_excel.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_excel.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_excel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btn_excel.ForeColor = System.Drawing.Color.White;
            this.btn_excel.Location = new System.Drawing.Point(810, 644);
            this.btn_excel.Name = "btn_excel";
            this.btn_excel.Size = new System.Drawing.Size(180, 45);
            this.btn_excel.TabIndex = 7;
            this.btn_excel.Text = "Excel";
            // 
            // btn_imp_recette
            // 
            this.btn_imp_recette.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btn_imp_recette.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btn_imp_recette.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btn_imp_recette.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btn_imp_recette.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btn_imp_recette.ForeColor = System.Drawing.Color.White;
            this.btn_imp_recette.Location = new System.Drawing.Point(1075, 644);
            this.btn_imp_recette.Name = "btn_imp_recette";
            this.btn_imp_recette.Size = new System.Drawing.Size(180, 45);
            this.btn_imp_recette.TabIndex = 6;
            this.btn_imp_recette.Text = "Imprimer Recette";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(472, 602);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(100, 22);
            this.label1.TabIndex = 8;
            this.label1.Text = "Le totale :";
            // 
            // statistique
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1310, 710);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btn_excel);
            this.Controls.Add(this.btn_imp_recette);
            this.Controls.Add(this.btn_totale);
            this.Controls.Add(this.btn_chart);
            this.Controls.Add(this.btn_filtre_1);
            this.Controls.Add(this.btn_imprimer_depence);
            this.Controls.Add(this.cbx_2);
            this.Controls.Add(this.cbx_1);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "statistique";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "statistique";
            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.DataGridView_depence)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.DataGridView_recette)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private Guna.UI2.WinForms.Guna2DataGridViewStyler guna2DataGridViewStyler1;
        private Guna.UI2.WinForms.Guna2Button btn_filtre_1;
        private Guna.UI2.WinForms.Guna2ComboBox cbx_2;
        private Guna.UI2.WinForms.Guna2ComboBox cbx_1;
        private Guna.UI2.WinForms.Guna2DataGridView DataGridView_depence;
        private Guna.UI2.WinForms.Guna2DataGridView DataGridView_recette;
        private Guna.UI2.WinForms.Guna2Button btn_imprimer_depence;
        private Guna.UI2.WinForms.Guna2Button btn_chart;
        private Guna.UI2.WinForms.Guna2Button btn_totale;
        private Guna.UI2.WinForms.Guna2Button btn_excel;
        private Guna.UI2.WinForms.Guna2Button btn_imp_recette;
        private System.Windows.Forms.Label label1;
    }
}