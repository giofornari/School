using ArteLib;

namespace ArteForms
{
    public partial class WindowFormVarie : Form
    {
        Db db = new Db(Properties.Settings.Default.cs);

        public WindowFormVarie()
        {
            InitializeComponent();

            cmbCitta.DisplayMember = "Citta";
            cmbCitta.ValueMember = "Citta";
            cmbCitta.DataSource = db.Citta();
            cmbCitta.SelectedIndex = -1;

            cmbTec.DisplayMember = "Tecnica";
            cmbTec.ValueMember = "Tecnica";
            cmbTec.DataSource = db.Tecniche();
            cmbTec.SelectedIndex = -1;
        }

        private void btnTra_Click(object sender, EventArgs e)
        {
            dgv.DataSource = db.ArtistiTra(int.Parse(txtN1.Text), int.Parse(txtN2.Text));
        }

        private void btnNome_Click(object sender, EventArgs e)
        {
            dgv.DataSource = db.ArtistiNome(txtNome.Text);
        }

        private void cmbCitta_SelectionChangeCommitted(object sender, EventArgs e)
        {
            dgv.DataSource = db.MuseiCitta(cmbCitta.SelectedValue.ToString());
        }

        private void cmbTec_SelectionChangeCommitted(object sender, EventArgs e)
        {
            dgv.DataSource = db.OpereTecnica(cmbTec.SelectedValue.ToString());
        }

        private void btnAnno_Click(object sender, EventArgs e)
        {
            dgv.DataSource = db.OpereAnno(int.Parse(txtAnno.Text));
        }
    }
}
