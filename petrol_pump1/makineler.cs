using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace petrol_pump1
{
    public partial class makineler : Form
    {
        public makineler()
        {
            InitializeComponent();
            GetFuel();
            showmachine();
        }
        funcksion Fx = new funcksion();
        private void GetFuel()
        {
            string Query = "select * from Fueltb";
            string Col = "FID";
            Fx.Fillcombo(Query, Col, fuelcb);
        }
        private void showmachine()
        {
            string Query = "select * from makinetbl";
            DataSet ds = Fx.Showdata(Query);
            machinelist.DataSource = ds.Tables[0];
        }
        private void clear()
        {
            fuelcb.SelectedIndex = -1;
            descbt.Text = "";
            combt.SelectedIndex = -1;
        }
        int key = 0;
        private void savebtn_Click(object sender, EventArgs e)
        {
            if (fuelcb.SelectedIndex == -1 || combt.SelectedIndex == -1 || descbt.Text == "")
            {
                MessageBox.Show("Tüm bilgileri giriniz!!!!");
            }
            else
            {
                string fuel = fuelcb.SelectedValue.ToString();
                string des = descbt.Text;
                string comb = combt.SelectedItem.ToString();


                try
                {

                    string Query = "insert into makinetbl values(" + fuel + ",'" + comb + "','" + des + "')";
                    Fx.Setdata(Query, "makine eklendi!");
                    showmachine();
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
            if (fuelcb.SelectedIndex == -1 || combt.SelectedIndex == -1 || descbt.Text == "")
            {
                MessageBox.Show("Tüm bilgileri giriniz!!!!");
            }
            else
            {
                string fuel = fuelcb.SelectedValue.ToString();
                string des = descbt.Text;
                string comb = combt.SelectedItem.ToString();


                try
                {

                    string Query = "update makinetbl set Mfuel=" + fuel + ",company='" + comb + "',des='" + des + "'where MId='" + key + "'";
                    Fx.Setdata(Query, "makine bilgileri güncellendi !");
                    showmachine();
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
                MessageBox.Show("Silmek için bir makine seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                try
                {
                    string Query = "DELETE FROM makinetbl WHERE MId = @mıd";
                    using (SqlConnection Con = Fx.getconnection())
                    {
                        Con.Open();
                        using (SqlCommand cmd = new SqlCommand(Query, Con))
                        {
                            cmd.Parameters.AddWithValue("@mıd", key);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    MessageBox.Show("makine başarıyla silindi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    showmachine();
                    clear();
                    key = 0;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void machinelist_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                fuelcb.Text = machinelist.Rows[e.RowIndex].Cells[1].Value?.ToString();
                combt.Text = machinelist.Rows[e.RowIndex].Cells[2].Value?.ToString();
                descbt.Text = machinelist.Rows[e.RowIndex].Cells[3].Value?.ToString();

                if (descbt.Text == "")
                {
                    key = 0;
                }
                else
                {
                    key = Convert.ToInt32(machinelist.Rows[e.RowIndex].Cells[0].Value?.ToString());
                }
            }
            else
            {
                MessageBox.Show("Geçersiz bir satır seçildi!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
