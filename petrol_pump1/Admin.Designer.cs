namespace petrol_pump1
{
    partial class Admin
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
            this.labelControl3 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            this.silbtn = new System.Windows.Forms.Button();
            this.düzenlebtn = new System.Windows.Forms.Button();
            this.adminliste = new System.Windows.Forms.DataGridView();
            this.kaydetbtn = new System.Windows.Forms.Button();
            this.adsifre = new System.Windows.Forms.TextBox();
            this.adminname = new System.Windows.Forms.TextBox();
            this.adphone = new System.Windows.Forms.TextBox();
            this.admail = new System.Windows.Forms.TextBox();
            this.labelControl4 = new DevExpress.XtraEditors.LabelControl();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.adminliste)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // labelControl3
            // 
            this.labelControl3.Appearance.ForeColor = System.Drawing.Color.White;
            this.labelControl3.Appearance.Options.UseForeColor = true;
            this.labelControl3.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical;
            this.labelControl3.Location = new System.Drawing.Point(83, 279);
            this.labelControl3.Name = "labelControl3";
            this.labelControl3.Size = new System.Drawing.Size(150, 16);
            this.labelControl3.TabIndex = 43;
            this.labelControl3.Text = "phone";
            // 
            // labelControl2
            // 
            this.labelControl2.Appearance.ForeColor = System.Drawing.Color.White;
            this.labelControl2.Appearance.Options.UseForeColor = true;
            this.labelControl2.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical;
            this.labelControl2.Location = new System.Drawing.Point(83, 221);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(150, 16);
            this.labelControl2.TabIndex = 42;
            this.labelControl2.Text = "şifre";
            // 
            // labelControl1
            // 
            this.labelControl1.Appearance.ForeColor = System.Drawing.Color.White;
            this.labelControl1.Appearance.Options.UseForeColor = true;
            this.labelControl1.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical;
            this.labelControl1.Location = new System.Drawing.Point(83, 163);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(150, 16);
            this.labelControl1.TabIndex = 41;
            this.labelControl1.Text = "isim";
            // 
            // silbtn
            // 
            this.silbtn.BackColor = System.Drawing.Color.Red;
            this.silbtn.ForeColor = System.Drawing.Color.White;
            this.silbtn.Location = new System.Drawing.Point(115, 445);
            this.silbtn.Name = "silbtn";
            this.silbtn.Size = new System.Drawing.Size(100, 47);
            this.silbtn.TabIndex = 40;
            this.silbtn.Text = "siil";
            this.silbtn.UseVisualStyleBackColor = false;
            this.silbtn.Click += new System.EventHandler(this.silbtn_Click);
            // 
            // düzenlebtn
            // 
            this.düzenlebtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.düzenlebtn.ForeColor = System.Drawing.Color.White;
            this.düzenlebtn.Location = new System.Drawing.Point(188, 390);
            this.düzenlebtn.Name = "düzenlebtn";
            this.düzenlebtn.Size = new System.Drawing.Size(100, 47);
            this.düzenlebtn.TabIndex = 39;
            this.düzenlebtn.Text = "düzenle";
            this.düzenlebtn.UseVisualStyleBackColor = false;
            this.düzenlebtn.Click += new System.EventHandler(this.düzenlebtn_Click);
            // 
            // adminliste
            // 
            this.adminliste.BackgroundColor = System.Drawing.SystemColors.ActiveCaption;
            this.adminliste.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.adminliste.GridColor = System.Drawing.SystemColors.ButtonHighlight;
            this.adminliste.Location = new System.Drawing.Point(319, 101);
            this.adminliste.Name = "adminliste";
            this.adminliste.RowHeadersWidth = 51;
            this.adminliste.RowTemplate.Height = 24;
            this.adminliste.Size = new System.Drawing.Size(543, 336);
            this.adminliste.TabIndex = 38;
            this.adminliste.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.adminliste_CellContentClick);
            // 
            // kaydetbtn
            // 
            this.kaydetbtn.BackColor = System.Drawing.Color.Lime;
            this.kaydetbtn.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.kaydetbtn.Location = new System.Drawing.Point(61, 390);
            this.kaydetbtn.Name = "kaydetbtn";
            this.kaydetbtn.Size = new System.Drawing.Size(100, 47);
            this.kaydetbtn.TabIndex = 37;
            this.kaydetbtn.Text = "Kaydet";
            this.kaydetbtn.UseVisualStyleBackColor = false;
            this.kaydetbtn.Click += new System.EventHandler(this.kaydetbtn_Click);
            // 
            // adsifre
            // 
            this.adsifre.Location = new System.Drawing.Point(83, 255);
            this.adsifre.Multiline = true;
            this.adsifre.Name = "adsifre";
            this.adsifre.Size = new System.Drawing.Size(168, 22);
            this.adsifre.TabIndex = 35;
            // 
            // adminname
            // 
            this.adminname.Location = new System.Drawing.Point(83, 194);
            this.adminname.Multiline = true;
            this.adminname.Name = "adminname";
            this.adminname.Size = new System.Drawing.Size(168, 22);
            this.adminname.TabIndex = 34;
            // 
            // adphone
            // 
            this.adphone.Location = new System.Drawing.Point(83, 310);
            this.adphone.Multiline = true;
            this.adphone.Name = "adphone";
            this.adphone.Size = new System.Drawing.Size(168, 22);
            this.adphone.TabIndex = 44;
            // 
            // admail
            // 
            this.admail.Location = new System.Drawing.Point(83, 362);
            this.admail.Multiline = true;
            this.admail.Name = "admail";
            this.admail.Size = new System.Drawing.Size(168, 22);
            this.admail.TabIndex = 45;
            // 
            // labelControl4
            // 
            this.labelControl4.Appearance.ForeColor = System.Drawing.Color.White;
            this.labelControl4.Appearance.Options.UseForeColor = true;
            this.labelControl4.AutoSizeMode = DevExpress.XtraEditors.LabelAutoSizeMode.Vertical;
            this.labelControl4.Location = new System.Drawing.Point(83, 340);
            this.labelControl4.Name = "labelControl4";
            this.labelControl4.Size = new System.Drawing.Size(150, 16);
            this.labelControl4.TabIndex = 46;
            this.labelControl4.Text = "Mail";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::petrol_pump1.Properties.Resources.glogo;
            this.pictureBox1.Location = new System.Drawing.Point(83, 37);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(132, 105);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 47;
            this.pictureBox1.TabStop = false;
            // 
            // Admin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.BackgroundImage = global::petrol_pump1.Properties.Resources.garka;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(927, 538);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.labelControl4);
            this.Controls.Add(this.admail);
            this.Controls.Add(this.adphone);
            this.Controls.Add(this.labelControl3);
            this.Controls.Add(this.labelControl2);
            this.Controls.Add(this.labelControl1);
            this.Controls.Add(this.silbtn);
            this.Controls.Add(this.düzenlebtn);
            this.Controls.Add(this.adminliste);
            this.Controls.Add(this.kaydetbtn);
            this.Controls.Add(this.adsifre);
            this.Controls.Add(this.adminname);
            this.Name = "Admin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Admin";
            ((System.ComponentModel.ISupportInitialize)(this.adminliste)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraEditors.LabelControl labelControl3;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private System.Windows.Forms.Button silbtn;
        private System.Windows.Forms.Button düzenlebtn;
        private System.Windows.Forms.DataGridView adminliste;
        private System.Windows.Forms.Button kaydetbtn;
        private System.Windows.Forms.TextBox adsifre;
        private System.Windows.Forms.TextBox adminname;
        private System.Windows.Forms.TextBox adphone;
        private System.Windows.Forms.TextBox admail;
        private DevExpress.XtraEditors.LabelControl labelControl4;
        private System.Windows.Forms.PictureBox pictureBox1;
    }
}