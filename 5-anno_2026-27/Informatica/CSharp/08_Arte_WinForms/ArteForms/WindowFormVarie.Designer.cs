namespace ArteForms
{
    partial class WindowFormVarie
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txtN1 = new System.Windows.Forms.TextBox();
            this.txtN2 = new System.Windows.Forms.TextBox();
            this.btnTra = new System.Windows.Forms.Button();
            this.txtNome = new System.Windows.Forms.TextBox();
            this.btnNome = new System.Windows.Forms.Button();
            this.cmbCitta = new System.Windows.Forms.ComboBox();
            this.cmbTec = new System.Windows.Forms.ComboBox();
            this.txtAnno = new System.Windows.Forms.TextBox();
            this.btnAnno = new System.Windows.Forms.Button();
            this.dgv = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.SuspendLayout();
            // label1
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 18);
            this.label1.Name = "label1";
            this.label1.Text = "Artisti vissuti tra";
            // txtN1
            this.txtN1.Location = new System.Drawing.Point(150, 15);
            this.txtN1.Name = "txtN1";
            this.txtN1.Size = new System.Drawing.Size(70, 23);
            // label2
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(228, 18);
            this.label2.Name = "label2";
            this.label2.Text = "e";
            // txtN2
            this.txtN2.Location = new System.Drawing.Point(250, 15);
            this.txtN2.Name = "txtN2";
            this.txtN2.Size = new System.Drawing.Size(70, 23);
            // btnTra
            this.btnTra.Location = new System.Drawing.Point(335, 14);
            this.btnTra.Name = "btnTra";
            this.btnTra.Size = new System.Drawing.Size(90, 25);
            this.btnTra.Text = "Cerca";
            this.btnTra.UseVisualStyleBackColor = true;
            this.btnTra.Click += new System.EventHandler(this.btnTra_Click);
            // label3
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 58);
            this.label3.Name = "label3";
            this.label3.Text = "Nome artista";
            // txtNome
            this.txtNome.Location = new System.Drawing.Point(150, 55);
            this.txtNome.Name = "txtNome";
            this.txtNome.Size = new System.Drawing.Size(170, 23);
            // btnNome
            this.btnNome.Location = new System.Drawing.Point(335, 54);
            this.btnNome.Name = "btnNome";
            this.btnNome.Size = new System.Drawing.Size(90, 25);
            this.btnNome.Text = "Cerca";
            this.btnNome.UseVisualStyleBackColor = true;
            this.btnNome.Click += new System.EventHandler(this.btnNome_Click);
            // label4
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(12, 98);
            this.label4.Name = "label4";
            this.label4.Text = "Musei della citta'";
            // cmbCitta
            this.cmbCitta.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCitta.Location = new System.Drawing.Point(150, 95);
            this.cmbCitta.Name = "cmbCitta";
            this.cmbCitta.Size = new System.Drawing.Size(170, 23);
            this.cmbCitta.SelectionChangeCommitted += new System.EventHandler(this.cmbCitta_SelectionChangeCommitted);
            // label5
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(12, 138);
            this.label5.Name = "label5";
            this.label5.Text = "Opere per tecnica";
            // cmbTec
            this.cmbTec.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTec.Location = new System.Drawing.Point(150, 135);
            this.cmbTec.Name = "cmbTec";
            this.cmbTec.Size = new System.Drawing.Size(170, 23);
            this.cmbTec.SelectionChangeCommitted += new System.EventHandler(this.cmbTec_SelectionChangeCommitted);
            // label6
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(12, 178);
            this.label6.Name = "label6";
            this.label6.Text = "Opere per anno";
            // txtAnno
            this.txtAnno.Location = new System.Drawing.Point(150, 175);
            this.txtAnno.Name = "txtAnno";
            this.txtAnno.Size = new System.Drawing.Size(70, 23);
            // btnAnno
            this.btnAnno.Location = new System.Drawing.Point(335, 174);
            this.btnAnno.Name = "btnAnno";
            this.btnAnno.Size = new System.Drawing.Size(90, 25);
            this.btnAnno.Text = "Cerca";
            this.btnAnno.UseVisualStyleBackColor = true;
            this.btnAnno.Click += new System.EventHandler(this.btnAnno_Click);
            // dgv
            this.dgv.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv.Location = new System.Drawing.Point(12, 215);
            this.dgv.Name = "dgv";
            this.dgv.ReadOnly = true;
            this.dgv.Size = new System.Drawing.Size(796, 293);
            // WindowFormVarie
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(820, 520);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtN1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtN2);
            this.Controls.Add(this.btnTra);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtNome);
            this.Controls.Add(this.btnNome);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.cmbCitta);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.cmbTec);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txtAnno);
            this.Controls.Add(this.btnAnno);
            this.Controls.Add(this.dgv);
            this.Name = "WindowFormVarie";
            this.Text = "Varie";
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtN1;
        private System.Windows.Forms.TextBox txtN2;
        private System.Windows.Forms.Button btnTra;
        private System.Windows.Forms.TextBox txtNome;
        private System.Windows.Forms.Button btnNome;
        private System.Windows.Forms.ComboBox cmbCitta;
        private System.Windows.Forms.ComboBox cmbTec;
        private System.Windows.Forms.TextBox txtAnno;
        private System.Windows.Forms.Button btnAnno;
        private System.Windows.Forms.DataGridView dgv;
    }
}
