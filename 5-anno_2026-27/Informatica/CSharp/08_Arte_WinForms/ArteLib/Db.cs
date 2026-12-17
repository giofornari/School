using System.Data;
using System.Data.SqlClient;

namespace ArteLib
{
    public class Db
    {
        string cs;

        public Db(string c)
        {
            cs = c;
        }

        DataTable Q(string sql)
        {
            SqlDataAdapter da = new SqlDataAdapter(sql, cs);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public DataTable Musei()
        {
            return Q("SELECT CodM, Nome FROM Musei ORDER BY Nome");
        }

        public DataTable QuadriMuseo(int cm)
        {
            return Q("SELECT * FROM Opere WHERE CodM = " + cm);
        }

        public DataTable ArtistiTra(int n1, int n2)
        {
            return Q("SELECT * FROM Artisti WHERE annoNascita >= " + n1 + " AND annoMorte <= " + n2);
        }

        public DataTable ArtistiNome(string n)
        {
            return Q("SELECT Nome, annoNascita FROM Artisti WHERE Nome = '" + n + "'");
        }

        public DataTable Citta()
        {
            return Q("SELECT DISTINCT Citta FROM Musei ORDER BY Citta");
        }

        public DataTable MuseiCitta(string c)
        {
            return Q("SELECT * FROM Musei WHERE Citta = '" + c + "'");
        }

        public DataTable Tecniche()
        {
            return Q("SELECT DISTINCT Tecnica FROM Opere ORDER BY Tecnica");
        }

        public DataTable OpereTecnica(string t)
        {
            return Q("SELECT * FROM Opere WHERE Tecnica = '" + t + "'");
        }

        public DataTable OpereAnno(int a)
        {
            return Q("SELECT * FROM Opere WHERE Anno = " + a);
        }
    }
}
