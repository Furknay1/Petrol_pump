using DevExpress.XtraBars;
using System;

namespace petrol_pump1
{
    public partial class dashboard : DevExpress.XtraBars.Ribbon.RibbonForm
    {
        public dashboard()
        {
            InitializeComponent();
        }

        private void barButtonItem1_ItemClick(object sender, ItemClickEventArgs e)
        {
            tedarikci td = new tedarikci();
            td.Show();
        }

        private void barButtonItem2_ItemClick(object sender, ItemClickEventArgs e)
        {
            yakit yt = new yakit();
            yt.Show();
        }

        private void l_ItemClick(object sender, ItemClickEventArgs e)
        {
            makineler mk = new makineler();
            mk.Show();
        }

        private void Per_ItemClick(object sender, ItemClickEventArgs e)
        {
            personeller pr = new personeller();
            pr.Show();
        }

        private void barButtonItem9_ItemClick(object sender, ItemClickEventArgs e)
        {
            Admin ad = new Admin();
            ad.Show();
        }

        private void barButtonItem3_ItemClick(object sender, ItemClickEventArgs e)
        {
            fatura FT = new fatura();
            FT.Show();
        }

        private void dashboard_Load(object sender, EventArgs e)
        {
            dash2 dh = new dash2();
            dh.MdiParent = this;
            dh.Show();
        }
    }
}