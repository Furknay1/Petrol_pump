using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace petrol_pump1
{
    public partial class fatura : Form
    {
        public fatura()
        {
            InitializeComponent();
            Getmakine();
            Getfuel();
            showfatur();
        }
        funcksion Fx = new funcksion();
        private void Getmakine()
        {
            string Query = "select * from makinetbl";
            string Col = "MId";
            Fx.Fillcombo(Query, Col, makine);
        }
        private void Getfuel()
        {
            string Query = "select * from Fueltb";
            string Col = "FID";
            Fx.Fillcombo(Query, Col, fuelcb);
        }
        private void showfatur()
        {
            string Query = "select * from fatura";
            DataSet ds = Fx.Showdata(Query);
            billist.DataSource = ds.Tables[0];
        }
        private void clear()
        {
            fiyat.Text = "";
            miktar.Text = "";
            makine.SelectedIndex = -1;
            fuelcb.SelectedIndex = -1;
        }

        int key = 0;
        private void savebtn_Click(object sender, EventArgs e)
        {
            if (fiyat.Text == "" || miktar.Text == "" || makine.SelectedIndex == -1 || fuelcb.SelectedIndex == -1)
            {
                MessageBox.Show("Tüm bilgileri giriniz!!!!");
            }
            else
            {
                string fuel = fuelcb.SelectedValue.ToString();
                string mikat = miktar.Text;
                string fiyatt = fiyat.Text;
                string makin = makine.SelectedValue.ToString();


                try
                {

                    string Query = "insert into fatura values('" + makin + "','" + fuel + "','" + mikat + "','" + fiyatt + "')";
                    Fx.Setdata(Query, "fatura bilgileri eklendi!");
                    showfatur();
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
            if (fiyat.Text == "" || miktar.Text == "" || makine.SelectedIndex == -1 || fuelcb.SelectedIndex == -1)
            {
                MessageBox.Show("Tüm bilgileri giriniz!!!!");
            }
            else
            {
                string fuel = fuelcb.SelectedValue.ToString();
                string mikat = miktar.Text;
                string fiyatt = fiyat.Text;
                string makin = makine.SelectedValue.ToString();
                try
                {

                    string Query = "update fatura set makine='" + makin + "',yakit='" + fuel + "',miktar='" + mikat + "',fiyat'" + fiyatt + "'where FatId='" + key + "'";

                    Fx.Setdata(Query, "fatura bilgileri güncellendi!");
                    showfatur();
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
                MessageBox.Show("Silmek için bir fatura seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                try
                {
                    string Query = "DELETE FROM fatura WHERE FatId = @fId";
                    using (SqlConnection Con = Fx.getconnection())
                    {
                        Con.Open();
                        using (SqlCommand cmd = new SqlCommand(Query, Con))
                        {
                            cmd.Parameters.AddWithValue("@fId", key);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    MessageBox.Show("fatura bilgileri başarıyla silindi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    showfatur();
                    clear();
                    key = 0;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void billist_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                fuelcb.Text = billist.Rows[e.RowIndex].Cells[1].Value?.ToString();
                makine.Text = billist.Rows[e.RowIndex].Cells[2].Value?.ToString();
                miktar.Text = billist.Rows[e.RowIndex].Cells[3].Value?.ToString();
                fiyat.Text = billist.Rows[e.RowIndex].Cells[4].Value?.ToString();

                if (string.IsNullOrEmpty(miktar.Text))
                {
                    key = 0;
                }
                else
                {
                    key = Convert.ToInt32(billist.Rows[e.RowIndex].Cells[0].Value?.ToString());
                }
            }
            else
            {
                MessageBox.Show("Geçersiz bir satır seçildi!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
