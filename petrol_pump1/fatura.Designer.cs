namespace petrol_pump1
{
    partial class fatura
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label2 = new System.Windows.Forms.Label();
            this.fuelcb = new System.Windows.Forms.ComboBox();
            this.makine = new System.Windows.Forms.ComboBox();
            this.labelControl7 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl3 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.billist = new System.Windows.Forms.DataGridView();
            this.miktar = new System.Windows.Forms.TextBox();
            this.fiyat = new System.Windows.Forms.TextBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.deletebtn = new System.Windows.Forms.Button();
            this.editbtn = new System.Windows.Forms.Button();
            this.savebtn = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.billist)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Modern No. 20", 28.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(388, 20);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(156, 48);
            this.label2.TabIndex = 90;
            this.label2.Text = "Fatura";
            // 
            // fuelcb
            // 
            this.fuelcb.FormattingEnabled = true;
            this.fuelcb.Location = new System.Drawing.Point(33, 210);
            this.fuelcb.Name = "fuelcb";
            this.fuelcb.Size = new System.Drawing.Size(168, 24);
            this.fuelcb.TabIndex = 85;
            // 
            // makine
            // 
            this.makine.FormattingEnabled = true;
            this.makine.Location = new System.Drawing.Point(33, 158);
            this.makine.Name = "makine";
            this.makine.Size = new System.Drawing.Size(168, 24);
            this.makine.TabIndex = 84;
            // 
            // labelControl7
            // 
            this.labelControl7.Location = new System.Drawing.Point(33, 188);
            this.labelControl7.Name = "labelControl7";
            this.labelControl7.Size = new System.Drawing.Size(26, 16);
            this.labelControl7.TabIndex = 83;
            this.labelControl7.Text = "yakıt";
            // 
            // labelControl1
            // 
            this.labelControl1.Location = new System.Drawing.Point(33, 138);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(41, 16);
            this.labelControl1.TabIndex = 82;
            this.labelControl1.Text = "makine";
            // 
            // labelControl3
            // 
            this.labelControl3.Location = new System.Drawing.Point(33, 298);
            this.labelControl3.Name = "labelControl3";
            this.labelControl3.Size = new System.Drawing.Size(24, 16);
            this.labelControl3.TabIndex = 81;
            this.labelControl3.Text = "fiyat";
            // 
            // labelControl2
            // 
            this.labelControl2.Location = new System.Drawing.Point(33, 248);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(36, 16);
            this.labelControl2.TabIndex = 80;
            this.labelControl2.Text = "miktar";
            // 
            // billist
            // 
            this.billist.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.billist.Location = new System.Drawing.Point(252, 138);
            this.billist.Name = "billist";
            this.billist.RowHeadersWidth = 51;
            this.billist.RowTemplate.Height = 24;
            this.billist.Size = new System.Drawing.Size(581, 333);
            this.billist.TabIndex = 79;
            this.billist.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.billist_CellContentClick);
            // 
            // miktar
            // 
            this.miktar.Location = new System.Drawing.Point(33, 270);
            this.miktar.Multiline = true;
            this.miktar.Name = "miktar";
            this.miktar.Size = new System.Drawing.Size(168, 22);
            this.miktar.TabIndex = 78;
            // 
            // fiyat
            // 
            this.fiyat.Location = new System.Drawing.Point(33, 320);
            this.fiyat.Multiline = true;
            this.fiyat.Name = "fiyat";
            this.fiyat.Size = new System.Drawing.Size(168, 22);
            this.fiyat.TabIndex = 77;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::petrol_pump1.Properties.Resources.faturalogo;
            this.pictureBox1.Location = new System.Drawing.Point(62, 1);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(139, 132);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 89;
            this.pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::petrol_pump1.Properties.Resources.fatura1;
            this.pictureBox2.Location = new System.Drawing.Point(2, 1);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(905, 529);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 76;
            this.pictureBox2.TabStop = false;
            // 
            // deletebtn
            // 
            this.deletebtn.BackColor = System.Drawing.Color.Red;
            this.deletebtn.ForeColor = System.Drawing.Color.White;
            this.deletebtn.Location = new System.Drawing.Point(75, 426);
            this.deletebtn.Name = "deletebtn";
            this.deletebtn.Size = new System.Drawing.Size(100, 47);
            this.deletebtn.TabIndex = 93;
            this.deletebtn.Text = "siil";
            this.deletebtn.UseVisualStyleBackColor = false;
            this.deletebtn.Click += new System.EventHandler(this.deletebtn_Click_1);
            // 
            // editbtn
            // 
            this.editbtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.editbtn.ForeColor = System.Drawing.Color.White;
            this.editbtn.Location = new System.Drawing.Point(137, 373);
            this.editbtn.Name = "editbtn";
            this.editbtn.Size = new System.Drawing.Size(100, 47);
            this.editbtn.TabIndex = 92;
            this.editbtn.Text = "düzenle";
            this.editbtn.UseVisualStyleBackColor = false;
            this.editbtn.Click += new System.EventHandler(this.editbtn_Click_1);
            // 
            // savebtn
            // 
            this.savebtn.BackColor = System.Drawing.Color.Lime;
            this.savebtn.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.savebtn.Location = new System.Drawing.Point(12, 373);
            this.savebtn.Name = "savebtn";
            this.savebtn.Size = new System.Drawing.Size(100, 47);
            this.savebtn.TabIndex = 91;
            this.savebtn.Text = "Kaydet";
            this.savebtn.UseVisualStyleBackColor = false;
            this.savebtn.Click += new System.EventHandler(this.savebtn_Click);
            // 
            // fatura
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(908, 531);
            this.Controls.Add(this.deletebtn);
            this.Controls.Add(this.editbtn);
            this.Controls.Add(this.savebtn);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.fuelcb);
            this.Controls.Add(this.makine);
            this.Controls.Add(this.labelControl7);
            this.Controls.Add(this.labelControl1);
            this.Controls.Add(this.labelControl3);
            this.Controls.Add(this.labelControl2);
            this.Controls.Add(this.billist);
            this.Controls.Add(this.miktar);
            this.Controls.Add(this.fiyat);
            this.Controls.Add(this.pictureBox2);
            this.Name = "fatura";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "fatura";
            ((System.ComponentModel.ISupportInitialize)(this.billist)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.ComboBox fuelcb;
        private System.Windows.Forms.ComboBox makine;
        private DevExpress.XtraEditors.LabelControl labelControl7;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.LabelControl labelControl3;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private System.Windows.Forms.DataGridView billist;
        private System.Windows.Forms.TextBox miktar;
        private System.Windows.Forms.TextBox fiyat;
        private System.Windows.Forms.Button deletebtn;
        private System.Windows.Forms.Button editbtn;
        private System.Windows.Forms.Button savebtn;
    }
}