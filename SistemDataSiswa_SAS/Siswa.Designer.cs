namespace SistemDataSiswa_SAS
{
    partial class Siswa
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
            this.Tbsearch = new System.Windows.Forms.TextBox();
            this.dgvSiswa = new System.Windows.Forms.DataGridView();
            this.btnsearch = new System.Windows.Forms.Button();
            this.btndelete = new System.Windows.Forms.Button();
            this.btnupdate = new System.Windows.Forms.Button();
            this.btninsert = new System.Windows.Forms.Button();
            this.cbakhlak = new System.Windows.Forms.ComboBox();
            this.cbjurusan = new System.Windows.Forms.ComboBox();
            this.cbkls = new System.Windows.Forms.ComboBox();
            this.tbrata = new System.Windows.Forms.TextBox();
            this.tbnm = new System.Windows.Forms.TextBox();
            this.Tbnis = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSiswa)).BeginInit();
            this.SuspendLayout();
            // 
            // Tbsearch
            // 
            this.Tbsearch.Location = new System.Drawing.Point(393, 218);
            this.Tbsearch.Margin = new System.Windows.Forms.Padding(2);
            this.Tbsearch.Name = "Tbsearch";
            this.Tbsearch.Size = new System.Drawing.Size(335, 20);
            this.Tbsearch.TabIndex = 37;
            // 
            // dgvSiswa
            // 
            this.dgvSiswa.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dgvSiswa.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSiswa.Location = new System.Drawing.Point(19, 281);
            this.dgvSiswa.Margin = new System.Windows.Forms.Padding(2);
            this.dgvSiswa.Name = "dgvSiswa";
            this.dgvSiswa.RowHeadersWidth = 51;
            this.dgvSiswa.RowTemplate.Height = 24;
            this.dgvSiswa.Size = new System.Drawing.Size(761, 146);
            this.dgvSiswa.TabIndex = 36;
            this.dgvSiswa.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSiswa_CellContentClick);
            // 
            // btnsearch
            // 
            this.btnsearch.BackColor = System.Drawing.Color.LightGray;
            this.btnsearch.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnsearch.ForeColor = System.Drawing.Color.IndianRed;
            this.btnsearch.Location = new System.Drawing.Point(652, 181);
            this.btnsearch.Margin = new System.Windows.Forms.Padding(2);
            this.btnsearch.Name = "btnsearch";
            this.btnsearch.Size = new System.Drawing.Size(76, 24);
            this.btnsearch.TabIndex = 35;
            this.btnsearch.Text = "Search";
            this.btnsearch.UseVisualStyleBackColor = false;
            this.btnsearch.Click += new System.EventHandler(this.btnsearch_Click);
            // 
            // btndelete
            // 
            this.btndelete.BackColor = System.Drawing.Color.IndianRed;
            this.btndelete.Font = new System.Drawing.Font("Microsoft JhengHei UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btndelete.ForeColor = System.Drawing.Color.Firebrick;
            this.btndelete.Location = new System.Drawing.Point(393, 97);
            this.btndelete.Margin = new System.Windows.Forms.Padding(2);
            this.btndelete.Name = "btndelete";
            this.btndelete.Size = new System.Drawing.Size(76, 24);
            this.btndelete.TabIndex = 34;
            this.btndelete.Text = "Delete";
            this.btndelete.UseVisualStyleBackColor = false;
            this.btndelete.Click += new System.EventHandler(this.btndelete_Click);
            // 
            // btnupdate
            // 
            this.btnupdate.BackColor = System.Drawing.Color.DarkSeaGreen;
            this.btnupdate.Font = new System.Drawing.Font("Microsoft JhengHei UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnupdate.ForeColor = System.Drawing.Color.IndianRed;
            this.btnupdate.Location = new System.Drawing.Point(393, 58);
            this.btnupdate.Margin = new System.Windows.Forms.Padding(2);
            this.btnupdate.Name = "btnupdate";
            this.btnupdate.Size = new System.Drawing.Size(76, 24);
            this.btnupdate.TabIndex = 33;
            this.btnupdate.Text = "Update";
            this.btnupdate.UseVisualStyleBackColor = false;
            // 
            // btninsert
            // 
            this.btninsert.BackColor = System.Drawing.Color.Pink;
            this.btninsert.Font = new System.Drawing.Font("Microsoft JhengHei UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btninsert.ForeColor = System.Drawing.Color.IndianRed;
            this.btninsert.Location = new System.Drawing.Point(393, 19);
            this.btninsert.Margin = new System.Windows.Forms.Padding(2);
            this.btninsert.Name = "btninsert";
            this.btninsert.Size = new System.Drawing.Size(76, 24);
            this.btninsert.TabIndex = 32;
            this.btninsert.Text = "Insert";
            this.btninsert.UseVisualStyleBackColor = false;
            this.btninsert.Click += new System.EventHandler(this.btninsert_Click);
            // 
            // cbakhlak
            // 
            this.cbakhlak.FormattingEnabled = true;
            this.cbakhlak.Location = new System.Drawing.Point(159, 218);
            this.cbakhlak.Margin = new System.Windows.Forms.Padding(2);
            this.cbakhlak.Name = "cbakhlak";
            this.cbakhlak.Size = new System.Drawing.Size(188, 21);
            this.cbakhlak.TabIndex = 31;
            // 
            // cbjurusan
            // 
            this.cbjurusan.FormattingEnabled = true;
            this.cbjurusan.Location = new System.Drawing.Point(159, 176);
            this.cbjurusan.Margin = new System.Windows.Forms.Padding(2);
            this.cbjurusan.Name = "cbjurusan";
            this.cbjurusan.Size = new System.Drawing.Size(188, 21);
            this.cbjurusan.TabIndex = 30;
            // 
            // cbkls
            // 
            this.cbkls.FormattingEnabled = true;
            this.cbkls.Location = new System.Drawing.Point(159, 137);
            this.cbkls.Margin = new System.Windows.Forms.Padding(2);
            this.cbkls.Name = "cbkls";
            this.cbkls.Size = new System.Drawing.Size(188, 21);
            this.cbkls.TabIndex = 29;
            // 
            // tbrata
            // 
            this.tbrata.Location = new System.Drawing.Point(159, 92);
            this.tbrata.Margin = new System.Windows.Forms.Padding(2);
            this.tbrata.Name = "tbrata";
            this.tbrata.Size = new System.Drawing.Size(188, 20);
            this.tbrata.TabIndex = 28;
            // 
            // tbnm
            // 
            this.tbnm.Location = new System.Drawing.Point(159, 55);
            this.tbnm.Margin = new System.Windows.Forms.Padding(2);
            this.tbnm.Name = "tbnm";
            this.tbnm.Size = new System.Drawing.Size(188, 20);
            this.tbnm.TabIndex = 27;
            // 
            // Tbnis
            // 
            this.Tbnis.Location = new System.Drawing.Point(159, 16);
            this.Tbnis.Margin = new System.Windows.Forms.Padding(2);
            this.Tbnis.Name = "Tbnis";
            this.Tbnis.Size = new System.Drawing.Size(188, 20);
            this.Tbnis.TabIndex = 26;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft JhengHei UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.IndianRed;
            this.label7.Location = new System.Drawing.Point(15, 216);
            this.label7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(100, 20);
            this.label7.TabIndex = 25;
            this.label7.Text = "Nilai Akhlak";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft JhengHei UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.IndianRed;
            this.label6.Location = new System.Drawing.Point(15, 177);
            this.label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(69, 20);
            this.label6.TabIndex = 24;
            this.label6.Text = "Jurusan";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft JhengHei UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.IndianRed;
            this.label5.Location = new System.Drawing.Point(15, 137);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(49, 20);
            this.label5.TabIndex = 23;
            this.label5.Text = "Kelas";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft JhengHei UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.IndianRed;
            this.label4.Location = new System.Drawing.Point(15, 93);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(125, 20);
            this.label4.TabIndex = 22;
            this.label4.Text = "Rata Rata Nilai:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft JhengHei UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.IndianRed;
            this.label3.Location = new System.Drawing.Point(15, 54);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(128, 20);
            this.label3.TabIndex = 21;
            this.label3.Text = "Nama Lengkap:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft JhengHei UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.IndianRed;
            this.label2.Location = new System.Drawing.Point(15, 15);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(53, 20);
            this.label2.TabIndex = 20;
            this.label2.Text = "NISN:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft JhengHei UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.IndianRed;
            this.label1.Location = new System.Drawing.Point(389, 186);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(100, 19);
            this.label1.TabIndex = 38;
            this.label1.Text = "Search NISN";
            // 
            // Siswa
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.Tbsearch);
            this.Controls.Add(this.dgvSiswa);
            this.Controls.Add(this.btnsearch);
            this.Controls.Add(this.btndelete);
            this.Controls.Add(this.btnupdate);
            this.Controls.Add(this.btninsert);
            this.Controls.Add(this.cbakhlak);
            this.Controls.Add(this.cbjurusan);
            this.Controls.Add(this.cbkls);
            this.Controls.Add(this.tbrata);
            this.Controls.Add(this.tbnm);
            this.Controls.Add(this.Tbnis);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Name = "Siswa";
            this.Text = "Siswa";
            this.Load += new System.EventHandler(this.Siswa_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSiswa)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox Tbsearch;
        private System.Windows.Forms.DataGridView dgvSiswa;
        private System.Windows.Forms.Button btnsearch;
        private System.Windows.Forms.Button btndelete;
        private System.Windows.Forms.Button btnupdate;
        private System.Windows.Forms.Button btninsert;
        private System.Windows.Forms.ComboBox cbakhlak;
        private System.Windows.Forms.ComboBox cbjurusan;
        private System.Windows.Forms.ComboBox cbkls;
        private System.Windows.Forms.TextBox tbrata;
        private System.Windows.Forms.TextBox tbnm;
        private System.Windows.Forms.TextBox Tbnis;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
    }
}