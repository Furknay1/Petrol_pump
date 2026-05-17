using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace petrol_pump1
{
    public partial class tedarikci : Form
    {
        public tedarikci()
        {
            InitializeComponent();
            ShowSupplier();
        }
        funcksion Fx = new funcksion();
        private void ShowSupplier()
        {
            string Query = "select * from Supliertbl";
            DataSet ds = Fx.Showdata(Query);
            suplierlist.DataSource = ds.Tables[0];
        }
        private void clear()
        {
            key = 0;
            Supname.Text = "";
            Phonetb.Text = "";
            Adresstb.Text = "";
        }
        int key = 0;
        private void suplierlist_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                Supname.Text = suplierlist.Rows[e.RowIndex].Cells[1].Value?.ToString();
                Phonetb.Text = suplierlist.Rows[e.RowIndex].Cells[2].Value?.ToString();
                Adresstb.Text = suplierlist.Rows[e.RowIndex].Cells[3].Value?.ToString();

                if (string.IsNullOrEmpty(Supname.Text))
                {
                    key = 0;
                }
                else
                {
                    key = Convert.ToInt32(suplierlist.Rows[e.RowIndex].Cells[0].Value?.ToString());
                }
            }
            else
            {
                MessageBox.Show("Geçersiz bir satır seçildi!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void savebtn_Click_1(object sender, EventArgs e)
        {

            if (Adresstb.Text == "" || Phonetb.Text == "" || Supname.Text == "")
            {
                MessageBox.Show("Tüm bilgileri giriniz!!!!");
            }
            else
            {
                string Supplier = Supname.Text;
                string phone = Phonetb.Text;
                string address = Adresstb.Text;

                try
                {

                    string Query = "insert into Supliertbl values('" + Supplier + "','" + phone + "','" + address + "')";
                    Fx.Setdata(Query, "tedarikçi eklendi!");
                    ShowSupplier();
                    clear();
                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }



        private void editbtn_Click(object sender, EventArgs e)
        {
            if (Adresstb.Text == "" || Phonetb.Text == "" || Supname.Text == "")
            {
                MessageBox.Show("Tüm bilgileri giriniz!!!!");
            }
            else
            {
                string Supplier = Supname.Text;
                string phone = Phonetb.Text;
                string address = Adresstb.Text;

                try
                {

                    string Query = "update Supliertbl set Supname='" + Supplier + "',Supphone='" + phone + "',Supadress='" + address + "'where SupID='" + key + "'";


                    SqlConnection Con = Fx.getconnection();
                    Fx.Setdata(Query, "tedarkçi bilgileri güncellendi!");
                    ShowSupplier();
                    clear();
                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }

        private void deletebtn_Click(object sender, EventArgs e)
        {

            if (key == 0)
            {
                MessageBox.Show("Silmek için bir tedarikçi seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                try
                {
                    string Query = "DELETE FROM Supliertbl WHERE SupID = @SupID";
                    using (SqlConnection Con = Fx.getconnection())
                    {
                        Con.Open();
                        using (SqlCommand cmd = new SqlCommand(Query, Con))
                        {
                            cmd.Parameters.AddWithValue("@SupID", key);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    MessageBox.Show("Tedarikçi başarıyla silindi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ShowSupplier();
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
