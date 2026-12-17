using ArteLib;

namespace ArteForms
{
    public partial class WindowFormMusei : Form
    {
        Db db = new Db(Properties.Settings.Default.cs);

        public WindowFormMusei()
        {
            InitializeComponent();
            cmb.DisplayMember = "Nome";
            cmb.ValueMember = "CodM";
            cmb.DataSource = db.Musei();
            cmb.SelectedIndex = -1;
        }

        private void cmb_SelectionChangeCommitted(object sender, EventArgs e)
        {
            new WindowFormQuadri(Convert.ToInt32(cmb.SelectedValue)).Show();
        }
    }
}
