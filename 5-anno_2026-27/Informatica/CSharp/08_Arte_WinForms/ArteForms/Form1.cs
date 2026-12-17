namespace ArteForms
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnMusei_Click(object sender, EventArgs e)
        {
            new WindowFormMusei().Show();
        }

        private void btnVarie_Click(object sender, EventArgs e)
        {
            new WindowFormVarie().Show();
        }
    }
}
