namespace ArteForms
{
    partial class Form1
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
            this.btnMusei = new System.Windows.Forms.Button();
            this.btnVarie = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // btnMusei
            this.btnMusei.Location = new System.Drawing.Point(30, 30);
            this.btnMusei.Name = "btnMusei";
            this.btnMusei.Size = new System.Drawing.Size(200, 40);
            this.btnMusei.Text = "Musei";
            this.btnMusei.UseVisualStyleBackColor = true;
            this.btnMusei.Click += new System.EventHandler(this.btnMusei_Click);
            // btnVarie
            this.btnVarie.Location = new System.Drawing.Point(30, 90);
            this.btnVarie.Name = "btnVarie";
            this.btnVarie.Size = new System.Drawing.Size(200, 40);
            this.btnVarie.Text = "Varie";
            this.btnVarie.UseVisualStyleBackColor = true;
            this.btnVarie.Click += new System.EventHandler(this.btnVarie_Click);
            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(260, 160);
            this.Controls.Add(this.btnMusei);
            this.Controls.Add(this.btnVarie);
            this.Name = "Form1";
            this.Text = "Arte";
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Button btnMusei;
        private System.Windows.Forms.Button btnVarie;
    }
}
