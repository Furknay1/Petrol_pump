using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace petrol_pump1
{
    public partial class Admin : Form
    {
        public Admin()
        {
            InitializeComponent();
            showadmin();
        }
        funcksion Fx = new funcksion();
        private void showadmin()
        {
            string Query = "select * from Admin";
            DataSet ds = Fx.Showdata(Query);
            adminliste.DataSource = ds.Tables[0];
        }
        private void clear()
        {

            adminname.Text = "";
            adsifre.Text = "";
            adphone.Text = "";
            admail.Text = "";

        }
        private void kaydetbtn_Click(object sender, EventArgs e)
        {
            if (adminname.Text == "" || adsifre.Text == "" || adphone.Text == "" || admail.Text == "")
            {
                MessageBox.Show("Tüm bilgileri giriniz!!!!");
            }
            else
            {
                string name = adminname.Text;
                string sifre = adsifre.Text;
                string phone = adphone.Text;
                string mail = admail.Text;



                try
                {

                    string Query = "insert into Admin values('" + name + "','" + sifre + "','" + phone + "','" + mail + "')";
                    Fx.Setdata(Query, "admin eklendi!");
                    showadmin();
                    clear();
                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }
        int key = 0;
        private void düzenlebtn_Click(object sender, EventArgs e)
        {
            if (adminname.Text == "" || adsifre.Text == "" || adphone.Text == "" || admail.Text == "")
            {
                MessageBox.Show("Tüm bilgileri giriniz!!!!");
            }
            else
            {
                string name = adminname.Text;
                string sifre = adsifre.Text;
                string phone = adphone.Text;
                string mail = admail.Text;

                try
                {

                    string Query = "update Admin set name='" + name + "',sifre='" + sifre + "',phone='" + phone + "', mail = '" + mail + "'where AId='" + key + "'";


                    SqlConnection Con = Fx.getconnection();
                    Fx.Setdata(Query, "admin bilgileri güncellendi!");
                    showadmin();
                    clear();
                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }

        private void adminliste_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                adminname.Text = adminliste.Rows[e.RowIndex].Cells[1].Value?.ToString();
                adsifre.Text = adminliste.Rows[e.RowIndex].Cells[2].Value?.ToString();
                adphone.Text = adminliste.Rows[e.RowIndex].Cells[3].Value?.ToString();
                admail.Text = adminliste.Rows[e.RowIndex].Cells[4].Value?.ToString();


                if (string.IsNullOrEmpty(adminname.Text))
                {
                    key = 0;
                }
                else
                {
                    key = Convert.ToInt32(adminliste.Rows[e.RowIndex].Cells[0].Value?.ToString());
                }
            }
            else
            {
                MessageBox.Show("Geçersiz bir satır seçildi!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void silbtn_Click(object sender, EventArgs e)
        {
            if (key == 0)
            {
                MessageBox.Show("Silmek için bir admin seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                try
                {
                    string Query = "DELETE FROM Admin WHERE AId = @SupID";
                    using (SqlConnection Con = Fx.getconnection())
                    {
                        Con.Open();
                        using (SqlCommand cmd = new SqlCommand(Query, Con))
                        {
                            cmd.Parameters.AddWithValue("@SupID", key);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    MessageBox.Show("admin başarıyla silindi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    showadmin();
                    clear();
                    key = 0;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
