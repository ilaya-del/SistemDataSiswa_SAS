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
    public partial class Siswa : Form
    {
        string connString = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=SistemDataSiswa_SAS;Integrated Security=True";
        private string selectedID = "";
        public Siswa()
        {
            InitializeComponent();
        }

        private void Siswa_Load(object sender, EventArgs e)
        {
            cbjurusan.Items.Clear();
            cbjurusan.Items.Add("RPL");
            cbjurusan.Items.Add("MM");
            cbjurusan.Items.Add("TKJ");
            cbjurusan.Items.Add("AKL");
            cbjurusan.Items.Add("OTKP");

            cbkls.Items.Clear();
            cbkls.Items.Add("X");
            cbkls.Items.Add("XI");
            cbkls.Items.Add("XII");

            cbakhlak.Items.Clear();
            cbakhlak.Items.Add("A");
            cbakhlak.Items.Add("B");
            cbakhlak.Items.Add("C");
            cbakhlak.Items.Add("D");

            LoadData();

            dgvSiswa.ReadOnly = true;
            dgvSiswa.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }
        private void LoadData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();
                    SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM siswa ORDER BY nama", conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvSiswa.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message);
            }
        }
        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(Tbnis.Text) ||
                string.IsNullOrWhiteSpace(tbnm.Text) ||
                string.IsNullOrWhiteSpace(tbrata.Text) ||
                cbkls.SelectedIndex == -1 ||
                cbjurusan.SelectedIndex == -1 ||
                cbakhlak.SelectedIndex == -1)
            {
                MessageBox.Show("Semua field harus diisi!");
                return false;
            }
            if (!float.TryParse(tbrata.Text, out float _))
            {
                MessageBox.Show("Rata-rata nilai harus angka!");
                return false;
            }
            return true;
        }

        private void btninsert_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();

                    // Cek NISN unik
                    SqlCommand check = new SqlCommand("SELECT COUNT(*) FROM siswa WHERE nisn=@nisn", conn);
                    check.Parameters.AddWithValue("@nisn", Tbnis.Text);

                    if ((int)check.ExecuteScalar() > 0)
                    {
                        MessageBox.Show("NISN sudah terdaftar!");
                        return;
                    }

                    SqlCommand cmd = new SqlCommand(
                        "INSERT INTO siswa (nisn, nama, kelas, jurusan, nilai_akhlak, rata_nilai) " +
                        "VALUES (@nisn, @nama, @kelas, @jurusan, @akhlak, @rata)", conn);

                    cmd.Parameters.AddWithValue("@nisn", Tbnis.Text);
                    cmd.Parameters.AddWithValue("@nama", tbnm.Text);
                    cmd.Parameters.AddWithValue("@kelas", cbkls.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@jurusan", cbjurusan.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@akhlak", cbakhlak.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@rata", float.Parse(tbrata.Text));

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Data berhasil ditambahkan!");
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error inserting data: " + ex.Message);
            }
        }

        private void dgvSiswa_CellContentClick(object sender, DataGridViewCellEventArgs e)

        {
            if (e.RowIndex >= 0)
            {
                Tbnis.Text = dgvSiswa.Rows[e.RowIndex].Cells["nisn"].Value.ToString();
                tbnm.Text = dgvSiswa.Rows[e.RowIndex].Cells["nama"].Value.ToString();
                cbkls.Text = dgvSiswa.Rows[e.RowIndex].Cells["kelas"].Value.ToString();
                cbjurusan.Text = dgvSiswa.Rows[e.RowIndex].Cells["jurusan"].Value.ToString();
                cbakhlak.Text = dgvSiswa.Rows[e.RowIndex].Cells["nilai_akhlak"].Value.ToString();
                tbrata.Text = dgvSiswa.Rows[e.RowIndex].Cells["rata_nilai"].Value.ToString();

                // Simpan ID ke variabel
                selectedID = dgvSiswa.Rows[e.RowIndex].Cells["id"].Value.ToString();
            }
        }

        // ============================================
        // ================= UPDATE ====================
        // ============================================
        private void btnupdate_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();

                    SqlCommand cmd = new SqlCommand(
                        "UPDATE siswa SET nama=@nama, kelas=@kelas, jurusan=@jurusan, nilai_akhlak=@akhlak, rata_nilai=@rata " +
                        "WHERE nisn=@nisn", conn);

                    cmd.Parameters.AddWithValue("@nisn", Tbnis.Text);
                    cmd.Parameters.AddWithValue("@nama", tbnm.Text);
                    cmd.Parameters.AddWithValue("@kelas", cbkls.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@jurusan", cbjurusan.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@akhlak", cbakhlak.SelectedItem.ToString());
                    cmd.Parameters.AddWithValue("@rata", float.Parse(tbrata.Text));

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Data berhasil diperbarui!");
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Update: " + ex.Message);
            }
        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(selectedID))
            {
                MessageBox.Show("Pilih data yang ingin dihapus!");
                return;
            }

            DialogResult dr = MessageBox.Show("Yakin ingin menghapus data ini?",
                "Konfirmasi", MessageBoxButtons.YesNo);

            if (dr == DialogResult.No) return;

            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();

                    SqlCommand cmd = new SqlCommand("DELETE FROM siswa WHERE id=@id", conn);
                    cmd.Parameters.AddWithValue("@id", selectedID);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Data berhasil dihapus!");
                LoadData();
                selectedID = ""; // reset
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error Delete: " + ex.Message);
            }
        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT * FROM siswa WHERE nama LIKE @q OR nisn LIKE @q", conn);

                da.SelectCommand.Parameters.AddWithValue("@q", "%" + Tbsearch.Text + "%");

                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvSiswa.DataSource = dt;
            }
        }
    }
}
