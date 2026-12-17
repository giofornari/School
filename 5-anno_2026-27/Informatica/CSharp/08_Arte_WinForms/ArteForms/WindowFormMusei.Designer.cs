namespace ArteForms
{
    partial class WindowFormMusei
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
            this.cmb = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // cmb
            this.cmb.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb.FormattingEnabled = true;
            this.cmb.Location = new System.Drawing.Point(20, 20);
            this.cmb.Name = "cmb";
            this.cmb.Size = new System.Drawing.Size(260, 23);
            this.cmb.SelectionChangeCommitted += new System.EventHandler(this.cmb_SelectionChangeCommitted);
            // WindowFormMusei
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(300, 70);
            this.Controls.Add(this.cmb);
            this.Name = "WindowFormMusei";
            this.Text = "Musei";
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.ComboBox cmb;
    }
}
