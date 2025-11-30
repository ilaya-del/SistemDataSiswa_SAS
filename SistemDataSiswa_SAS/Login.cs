using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SistemDataSiswa_SAS
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();

            Tbpw.UseSystemPasswordChar = true;

            checkBox1.CheckedChanged += checkBox1_CheckedChanged;
            BtnEnter.Click += BtnEnter_Click;
            BtnCancel.Click += BtnCancel_Click;
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            Tbpw.UseSystemPasswordChar = !checkBox1.Checked;
        }

        private void BtnEnter_Click(object sender, EventArgs e)
        {
            string username = Tbus.Text.Trim();
            string password = Tbpw.Text.Trim();

            if (username == "" || password == "")
            {
                MessageBox.Show("Username atau Password tidak boleh kosong!");
                return;
            }

            // --- Koneksi ke Database ---
            string connStr = "Data Source=localhost\\SQLEXPRESS;Initial Catalog=SistemDataSiswa_SAS;Integrated Security=True;";
            SqlConnection conn = new SqlConnection(connStr);

            try
            {
                conn.Open();
                string query = "SELECT COUNT(*) FROM Users WHERE Username=@user AND Password=@pw";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@user", username);
                cmd.Parameters.AddWithValue("@pw", password);

                int result = (int)cmd.ExecuteScalar();

                if (result > 0)
                {
                    // Jika login berhasil → masuk ke Dashboard
                    Dahboard dash = new Dahboard();
                    dash.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Username atau Password salah!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }
    }
}
