namespace petrol_pump1
{
    partial class makineler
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
            this.label1 = new System.Windows.Forms.Label();
            this.fuelcb = new System.Windows.Forms.ComboBox();
            this.machinelist = new System.Windows.Forms.DataGridView();
            this.combt = new System.Windows.Forms.ComboBox();
            this.descbt = new System.Windows.Forms.TextBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.deletebtn = new System.Windows.Forms.Button();
            this.editbtn = new System.Windows.Forms.Button();
            this.savebtn = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.machinelist)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Modern No. 20", 28.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(355, 71);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(227, 48);
            this.label1.TabIndex = 55;
            this.label1.Text = "Makineler";
            // 
            // fuelcb
            // 
            this.fuelcb.FormattingEnabled = true;
            this.fuelcb.Location = new System.Drawing.Point(31, 181);
            this.fuelcb.Name = "fuelcb";
            this.fuelcb.Size = new System.Drawing.Size(168, 24);
            this.fuelcb.TabIndex = 50;
            // 
            // machinelist
            // 
            this.machinelist.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.machinelist.Location = new System.Drawing.Point(253, 181);
            this.machinelist.Name = "machinelist";
            this.machinelist.RowHeadersWidth = 51;
            this.machinelist.RowTemplate.Height = 24;
            this.machinelist.Size = new System.Drawing.Size(543, 287);
            this.machinelist.TabIndex = 49;
            this.machinelist.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.machinelist_CellContentClick_1);
            // 
            // combt
            // 
            this.combt.FormattingEnabled = true;
            this.combt.Items.AddRange(new object[] {
            "hero",
            "bp",
            "fb"});
            this.combt.Location = new System.Drawing.Point(31, 234);
            this.combt.Name = "combt";
            this.combt.Size = new System.Drawing.Size(168, 24);
            this.combt.TabIndex = 48;
            // 
            // descbt
            // 
            this.descbt.Location = new System.Drawing.Point(31, 286);
            this.descbt.Multiline = true;
            this.descbt.Name = "descbt";
            this.descbt.Size = new System.Drawing.Size(168, 76);
            this.descbt.TabIndex = 47;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::petrol_pump1.Properties.Resources.yakitlogo;
            this.pictureBox1.Location = new System.Drawing.Point(54, 44);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(128, 96);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 54;
            this.pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::petrol_pump1.Properties.Resources.makine1;
            this.pictureBox2.Location = new System.Drawing.Point(-1, 0);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(848, 479);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 46;
            this.pictureBox2.TabStop = false;
            // 
            // deletebtn
            // 
            this.deletebtn.BackColor = System.Drawing.Color.Red;
            this.deletebtn.ForeColor = System.Drawing.Color.White;
            this.deletebtn.Location = new System.Drawing.Point(75, 421);
            this.deletebtn.Name = "deletebtn";
            this.deletebtn.Size = new System.Drawing.Size(100, 47);
            this.deletebtn.TabIndex = 58;
            this.deletebtn.Text = "siil";
            this.deletebtn.UseVisualStyleBackColor = false;
            this.deletebtn.Click += new System.EventHandler(this.deletebtn_Click);
            // 
            // editbtn
            // 
            this.editbtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.editbtn.ForeColor = System.Drawing.Color.White;
            this.editbtn.Location = new System.Drawing.Point(137, 368);
            this.editbtn.Name = "editbtn";
            this.editbtn.Size = new System.Drawing.Size(100, 47);
            this.editbtn.TabIndex = 57;
            this.editbtn.Text = "düzenle";
            this.editbtn.UseVisualStyleBackColor = false;
            this.editbtn.Click += new System.EventHandler(this.editbtn_Click);
            // 
            // savebtn
            // 
            this.savebtn.BackColor = System.Drawing.Color.Lime;
            this.savebtn.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.savebtn.Location = new System.Drawing.Point(12, 368);
            this.savebtn.Name = "savebtn";
            this.savebtn.Size = new System.Drawing.Size(100, 47);
            this.savebtn.TabIndex = 56;
            this.savebtn.Text = "Kaydet";
            this.savebtn.UseVisualStyleBackColor = false;
            this.savebtn.Click += new System.EventHandler(this.savebtn_Click);
            // 
            // makineler
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(850, 480);
            this.Controls.Add(this.deletebtn);
            this.Controls.Add(this.editbtn);
            this.Controls.Add(this.savebtn);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.fuelcb);
            this.Controls.Add(this.machinelist);
            this.Controls.Add(this.combt);
            this.Controls.Add(this.descbt);
            this.Controls.Add(this.pictureBox2);
            this.Name = "makineler";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "makineler";
            ((System.ComponentModel.ISupportInitialize)(this.machinelist)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.ComboBox fuelcb;
        private System.Windows.Forms.DataGridView machinelist;
        private System.Windows.Forms.ComboBox combt;
        private System.Windows.Forms.TextBox descbt;
        private System.Windows.Forms.Button deletebtn;
        private System.Windows.Forms.Button editbtn;
        private System.Windows.Forms.Button savebtn;
    }
}