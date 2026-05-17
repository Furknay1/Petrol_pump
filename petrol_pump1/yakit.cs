using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace petrol_pump1
{
    public partial class yakit : Form
    {
        public yakit()
        {
            InitializeComponent();
            GetFuel();
            showfuel();
        }
        funcksion Fx = new funcksion();
        private void GetFuel()
        {
            string Query = "select * from Supliertbl";
            string Col = "SupID";
            Fx.Fillcombo(Query, Col, suplier);
        }
        private void showfuel()
        {
            string Query = "select * from Fueltb";
            DataSet ds = Fx.Showdata(Query);
            yakıtliste.DataSource = ds.Tables[0];
        }
        private void clear()
        {
            fnametb.Text = "";
            pricetb.Text = "";
            suplier.SelectedIndex = -1;
        }


        int key = 0;


        private void savebtn_Click(object sender, EventArgs e)
        {
            if (fnametb.Text == "" || pricetb.Text == "" || suplier.SelectedIndex == -1)
            {
                MessageBox.Show("Tüm bilgileri giriniz!!!!");
            }
            else
            {
                string name = fnametb.Text;
                string Price = pricetb.Text;
                string suplierr = suplier.SelectedValue.ToString();


                try
                {

                    string Query = "insert into Fueltb values('" + name + "','" + Price + "','" + suplierr + "')";
                    Fx.Setdata(Query, "Yakıt bilgileri eklendi!");
                    showfuel();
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

            if (fnametb.Text == "" || pricetb.Text == "" || suplier.SelectedIndex == -1)
            {
                MessageBox.Show("Tüm bilgileri giriniz!!!!");
            }
            else
            {
                string name = fnametb.Text;
                string Price = pricetb.Text;
                string suplierr = suplier.SelectedValue.ToString();


                try
                {

                    string Query = "update Fueltb set Fname='" + name + "',Fprice='" + Price + "',FSupıd='" + suplierr + "'where FID='" + key + "'";
                    Fx.Setdata(Query, "yakıt bilgileri güncellendi!");
                    showfuel();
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
                MessageBox.Show("Silmek için bir yakıt seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                try
                {
                    string Query = "DELETE FROM Fueltb WHERE FID = @fId";
                    using (SqlConnection Con = Fx.getconnection())
                    {
                        Con.Open();
                        using (SqlCommand cmd = new SqlCommand(Query, Con))
                        {
                            cmd.Parameters.AddWithValue("@fId", key);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    MessageBox.Show("yakıt bilgileri başarıyla silindi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    showfuel();
                    clear();
                    key = 0;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void yakıtliste_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                fnametb.Text = yakıtliste.Rows[e.RowIndex].Cells[1].Value?.ToString();
                pricetb.Text = yakıtliste.Rows[e.RowIndex].Cells[2].Value?.ToString();
                suplier.Text = yakıtliste.Rows[e.RowIndex].Cells[3].Value?.ToString();

                if (string.IsNullOrEmpty(fnametb.Text))
                {
                    key = 0;
                }
                else
                {
                    key = Convert.ToInt32(yakıtliste.Rows[e.RowIndex].Cells[0].Value?.ToString());
                }
            }
            else
            {
                MessageBox.Show("Geçersiz bir satır seçildi!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }
    }
}
