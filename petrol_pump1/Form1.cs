using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace petrol_pump1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        SqlConnection Con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\petrol_pump1.mdf;Integrated Security=True");
        public static string Username = "";
        public static string Adminname = "";

        private void giris_Click(object sender, EventArgs e)
        {
            if (uname.Text == "" || parola.Text == "")
            {
                MessageBox.Show("Lütfen kullanıcı adı ve şifre girin.");
                return;
            }

            try
            {
                Con.Open();

                // Kullanıcı girişini kontrol et
                SqlDataAdapter sda = new SqlDataAdapter(
                    "SELECT Role FROM ( " +
                    "SELECT name, sifre, 'Personel' AS Role FROM Staftbl " +
                    "UNION ALL " +
                    "SELECT name, sifre, 'Admin' AS Role FROM Admin ) AS Users " +
                    "WHERE name = @name AND sifre = @sifre", Con);

                sda.SelectCommand.Parameters.AddWithValue("@name", uname.Text);
                sda.SelectCommand.Parameters.AddWithValue("@sifre", parola.Text);

                DataTable dt = new DataTable();
                sda.Fill(dt);

                if (dt.Rows.Count > 0)
                {
                    string role = dt.Rows[0]["Role"].ToString();

                    if (role == "Personel")
                    {
                        Username = uname.Text;
                        fatura ft = new fatura();
                        ft.Show();
                        this.Hide();
                    }
                    else if (role == "Admin")
                    {
                        Username = uname.Text;
                        dashboard ft = new dashboard();
                        ft.Show();
                        this.Hide();
                    }
                }
                else
                {
                    MessageBox.Show("Yanlış kullanıcı adı veya şifre.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bir hata oluştu: " + ex.Message);
            }
            finally
            {
                Con.Close();
            }
        }
    }
}
