namespace petrol_pump1
{
    partial class tedarikci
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
            this.suplierlist = new System.Windows.Forms.DataGridView();
            this.Phonetb = new System.Windows.Forms.TextBox();
            this.Adresstb = new System.Windows.Forms.TextBox();
            this.Supname = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.namelblb = new DevExpress.XtraEditors.LabelControl();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl3 = new DevExpress.XtraEditors.LabelControl();
            this.deletebtn = new System.Windows.Forms.Button();
            this.editbtn = new System.Windows.Forms.Button();
            this.savebtn = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panel1 = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.suplierlist)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // suplierlist
            // 
            this.suplierlist.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.suplierlist.Location = new System.Drawing.Point(270, 146);
            this.suplierlist.Name = "suplierlist";
            this.suplierlist.RowHeadersWidth = 51;
            this.suplierlist.RowTemplate.Height = 24;
            this.suplierlist.Size = new System.Drawing.Size(495, 360);
            this.suplierlist.TabIndex = 29;
            this.suplierlist.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.suplierlist_CellContentClick_1);
            // 
            // Phonetb
            // 
            this.Phonetb.Location = new System.Drawing.Point(61, 244);
            this.Phonetb.Multiline = true;
            this.Phonetb.Name = "Phonetb";
            this.Phonetb.Size = new System.Drawing.Size(168, 22);
            this.Phonetb.TabIndex = 27;
            // 
            // Adresstb
            // 
            this.Adresstb.Location = new System.Drawing.Point(61, 307);
            this.Adresstb.Multiline = true;
            this.Adresstb.Name = "Adresstb";
            this.Adresstb.Size = new System.Drawing.Size(168, 93);
            this.Adresstb.TabIndex = 26;
            // 
            // Supname
            // 
            this.Supname.Location = new System.Drawing.Point(61, 168);
            this.Supname.Multiline = true;
            this.Supname.Name = "Supname";
            this.Supname.Size = new System.Drawing.Size(168, 22);
            this.Supname.TabIndex = 25;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Modern No. 20", 28.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(406, 47);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(214, 48);
            this.label1.TabIndex = 33;
            this.label1.Text = "Tedarikçi";
            // 
            // namelblb
            // 
            this.namelblb.Location = new System.Drawing.Point(61, 146);
            this.namelblb.Name = "namelblb";
            this.namelblb.Size = new System.Drawing.Size(33, 16);
            this.namelblb.TabIndex = 35;
            this.namelblb.Text = "Name";
            // 
            // labelControl2
            // 
            this.labelControl2.Location = new System.Drawing.Point(61, 222);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(43, 16);
            this.labelControl2.TabIndex = 36;
            this.labelControl2.Text = "Telefon";
            // 
            // labelControl3
            // 
            this.labelControl3.Location = new System.Drawing.Point(61, 285);
            this.labelControl3.Name = "labelControl3";
            this.labelControl3.Size = new System.Drawing.Size(33, 16);
            this.labelControl3.TabIndex = 37;
            this.labelControl3.Text = "Adres";
            // 
            // deletebtn
            // 
            this.deletebtn.BackColor = System.Drawing.Color.Red;
            this.deletebtn.ForeColor = System.Drawing.Color.White;
            this.deletebtn.Location = new System.Drawing.Point(102, 459);
            this.deletebtn.Name = "deletebtn";
            this.deletebtn.Size = new System.Drawing.Size(100, 47);
            this.deletebtn.TabIndex = 40;
            this.deletebtn.Text = "siil";
            this.deletebtn.UseVisualStyleBackColor = false;
            this.deletebtn.Click += new System.EventHandler(this.deletebtn_Click);
            // 
            // editbtn
            // 
            this.editbtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.editbtn.ForeColor = System.Drawing.Color.White;
            this.editbtn.Location = new System.Drawing.Point(164, 406);
            this.editbtn.Name = "editbtn";
            this.editbtn.Size = new System.Drawing.Size(100, 47);
            this.editbtn.TabIndex = 39;
            this.editbtn.Text = "düzenle";
            this.editbtn.UseVisualStyleBackColor = false;
            this.editbtn.Click += new System.EventHandler(this.editbtn_Click);
            // 
            // savebtn
            // 
            this.savebtn.BackColor = System.Drawing.Color.Lime;
            this.savebtn.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.savebtn.Location = new System.Drawing.Point(39, 406);
            this.savebtn.Name = "savebtn";
            this.savebtn.Size = new System.Drawing.Size(100, 47);
            this.savebtn.TabIndex = 38;
            this.savebtn.Text = "Kaydet";
            this.savebtn.UseVisualStyleBackColor = false;
            this.savebtn.Click += new System.EventHandler(this.savebtn_Click_1);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::petrol_pump1.Properties.Resources.tedarikci;
            this.pictureBox1.Location = new System.Drawing.Point(69, 11);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(160, 127);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 32;
            this.pictureBox1.TabStop = false;
            // 
            // panel1
            // 
            this.panel1.BackgroundImage = global::petrol_pump1.Properties.Resources.tedarik1;
            this.panel1.Controls.Add(this.suplierlist);
            this.panel1.Controls.Add(this.deletebtn);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.editbtn);
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Controls.Add(this.savebtn);
            this.panel1.Controls.Add(this.Supname);
            this.panel1.Controls.Add(this.labelControl3);
            this.panel1.Controls.Add(this.Adresstb);
            this.panel1.Controls.Add(this.labelControl2);
            this.panel1.Controls.Add(this.Phonetb);
            this.panel1.Controls.Add(this.namelblb);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(777, 532);
            this.panel1.TabIndex = 41;
            // 
            // tedarikci
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(777, 532);
            this.Controls.Add(this.panel1);
            this.Name = "tedarikci";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "tedarikci";
            ((System.ComponentModel.ISupportInitialize)(this.suplierlist)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.DataGridView suplierlist;
        private System.Windows.Forms.TextBox Phonetb;
        private System.Windows.Forms.TextBox Adresstb;
        private System.Windows.Forms.TextBox Supname;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private DevExpress.XtraEditors.LabelControl namelblb;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraEditors.LabelControl labelControl3;
        private System.Windows.Forms.Button deletebtn;
        private System.Windows.Forms.Button editbtn;
        private System.Windows.Forms.Button savebtn;
        private System.Windows.Forms.Panel panel1;
    }
}