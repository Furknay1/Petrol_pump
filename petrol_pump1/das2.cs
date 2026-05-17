using System;
using System.Data;
using System.Windows.Forms;

namespace petrol_pump1
{
    public partial class dash2 : Form
    {
        public dash2()
        {
            InitializeComponent();
        }
        funcksion Fx = new funcksion();

        private void button1_Click(object sender, EventArgs e)
        {
            string Query = "select * from Staftbl";
            DataSet ds = Fx.Showdata(Query);
            billist.DataSource = ds.Tables[0];
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string Query = "select * from Supliertbl";
            DataSet ds = Fx.Showdata(Query);
            billist.DataSource = ds.Tables[0];
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string Query = "select * from Fueltb";
            DataSet ds = Fx.Showdata(Query);
            billist.DataSource = ds.Tables[0];
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string Query = "select * from makinetbl";
            DataSet ds = Fx.Showdata(Query);
            billist.DataSource = ds.Tables[0];
        }

        private void button5_Click(object sender, EventArgs e)
        {
            string Query = "select * from fatura";
            DataSet ds = Fx.Showdata(Query);
            billist.DataSource = ds.Tables[0];
        }
        private void button6_Click(object sender, EventArgs e)
        {
            string Query = "select * from Admin";
            DataSet ds = Fx.Showdata(Query);
            billist.DataSource = ds.Tables[0];
        }

        private void das2_Load(object sender, EventArgs e)
        {

        }
    }
}
