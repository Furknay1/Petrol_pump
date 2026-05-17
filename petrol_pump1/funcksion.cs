using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace petrol_pump1
{
    public class funcksion
    {
        public SqlConnection Connection { get; internal set; }

        public SqlConnection getconnection()
        {
            SqlConnection Con = new SqlConnection();
            Con.ConnectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\petrol_pump1.mdf;Integrated Security=True";
            return Con;
        }
        public void Fillcombo(string Query, string Col, ComboBox Cb)
        {
            SqlConnection Con = getconnection();
            Con.Open();
            SqlCommand cmd = new SqlCommand(Query, Con);
            SqlDataReader Rdr;
            Rdr = cmd.ExecuteReader();
            DataTable de = new DataTable();
            de.Columns.Add(Col, typeof(int));
            de.Load(Rdr);
            Cb.ValueMember = Col;
            Cb.DataSource = de;
            Con.Close();

        }
        public DataSet Showdata(string Query)
        {
            SqlConnection Con = getconnection();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = Con;
            cmd.CommandText = Query;
            SqlDataAdapter sda = new SqlDataAdapter(cmd);
            DataSet ds = new DataSet();
            sda.Fill(ds);
            return ds;
        }
        public void Setdata(string Quert, string Msg)
        {
            SqlConnection Con = getconnection();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = Con;
            Con.Open();
            cmd.CommandText = Quert;
            cmd.ExecuteNonQuery();
            Con.Close();
            MessageBox.Show(Msg, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        internal void ExecuteCommand(SqlCommand cmd, string v)
        {
            throw new NotImplementedException();
        }
    }
}

