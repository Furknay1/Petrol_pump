using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace petrol_pump1
{
    public partial class personeller : Form
    {
        public personeller()
        {
            InitializeComponent();
            showstaf();
        }
        funcksion Fx = new funcksion();
        private void showstaf()
        {
            string Query = "select * from Staftbl";
            DataSet ds = Fx.Showdata(Query);
            slist.DataSource = ds.Tables[0];
        }
        private void clear()
        {

            pname.Text = "";
            psifre.Text = "";
            pphone.Text = "";
            padres.Text = "";
            pcinsiyet.SelectedIndex = -1;

        }
        int key = 0;

        private void savebtn_Click_1(object sender, EventArgs e)
        {
            if (pname.Text == "" || pphone.Text == "" || padres.Text == "" || pcinsiyet.SelectedIndex == -1 || psifre.Text == "")
            {
                MessageBox.Show("Tüm bilgileri giriniz!!!!");
            }
            else
            {
                string name = pname.Text;
                string sifre = psifre.Text;
                string phone = pphone.Text;
                string address = padres.Text;
                string cinsiyet = pcinsiyet.SelectedItem.ToString();


                try
                {

                    string Query = "insert into Staftbl values('" + name + "','" + sifre + "','" + phone + "','" + address + "','" + cinsiyet + "','" + pdogum.Value.Date + "','" + pbaslangıc.Value.Date + "')";
                    Fx.Setdata(Query, "personel eklendi!");
                    showstaf();
                    clear();
                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }

        private void editbtn_Click_1(object sender, EventArgs e)
        {
            if (pname.Text == "" || pphone.Text == "" || padres.Text == "" || pcinsiyet.SelectedIndex == -1 || psifre.Text == "")
            {
                MessageBox.Show("Tüm bilgileri giriniz!!!!");
            }
            else
            {
                string name = pname.Text;
                string sifre = psifre.Text;
                string phone = pphone.Text;
                string address = padres.Text;
                string cinsiyet = pcinsiyet.SelectedItem.ToString();

                try
                {

                    string Query = "update Staftbl set name='" + name + "',sifre='" + sifre + "',phone='" + phone + "', adres = '" + address + "', cinsiyet = '" + cinsiyet + "'where SId='" + key + "'";


                    SqlConnection Con = Fx.getconnection();
                    Fx.Setdata(Query, "personel bilgileri güncellendi!");
                    showstaf();
                    clear();
                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }

        private void deletebtn_Click_1(object sender, EventArgs e)
        {
            if (key == 0)
            {
                MessageBox.Show("Silmek için bir personel seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                try
                {
                    string Query = "DELETE FROM Staftbl WHERE SId = @SupID";
                    using (SqlConnection Con = Fx.getconnection())
                    {
                        Con.Open();
                        using (SqlCommand cmd = new SqlCommand(Query, Con))
                        {
                            cmd.Parameters.AddWithValue("@SupID", key);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    MessageBox.Show("personel başarıyla silindi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    showstaf();
                    clear();
                    key = 0;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void slist_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex >= 0)
            {
                pname.Text = slist.Rows[e.RowIndex].Cells[1].Value?.ToString();
                psifre.Text = slist.Rows[e.RowIndex].Cells[2].Value?.ToString();
                pphone.Text = slist.Rows[e.RowIndex].Cells[3].Value?.ToString();
                padres.Text = slist.Rows[e.RowIndex].Cells[4].Value?.ToString();
                pcinsiyet.Text = slist.Rows[e.RowIndex].Cells[5].Value?.ToString();
                pdogum.Text = slist.Rows[e.RowIndex].Cells[6].Value?.ToString();
                pbaslangıc.Text = slist.Rows[e.RowIndex].Cells[7].Value?.ToString();

                if (string.IsNullOrEmpty(pname.Text))
                {
                    key = 0;
                }
                else
                {
                    key = Convert.ToInt32(slist.Rows[e.RowIndex].Cells[0].Value?.ToString());
                }
            }
            else
            {
                MessageBox.Show("Geçersiz bir satır seçildi!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}

