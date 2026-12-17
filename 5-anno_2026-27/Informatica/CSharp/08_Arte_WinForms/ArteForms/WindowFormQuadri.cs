using ArteLib;

namespace ArteForms
{
    public partial class WindowFormQuadri : Form
    {
        public WindowFormQuadri(int cm)
        {
            InitializeComponent();
            Db db = new Db(Properties.Settings.Default.cs);
            dgv.DataSource = db.QuadriMuseo(cm);
        }
    }
}
