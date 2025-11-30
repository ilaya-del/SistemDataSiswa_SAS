using System;
using System.Windows.Forms;

namespace SistemDataSiswa_SAS
{
    public partial class Dahboard : Form
    {
        private Form ActiveForm = null;
        private bool _isMenuCollapsed = true;
        private const int WIDTH_COLLPASED = 70;
        private const int WIDTH_EXPANDED = 250;

        public Dahboard()
        {
            InitializeComponent();
        }

        private void OpenChildForm(Form childForm)
        {
            if (ActiveForm != null)
                ActiveForm.Close();

            ActiveForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            PanelContent.Controls.Clear();
            PanelContent.Controls.Add(childForm);
            PanelContent.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
            label1.Text = childForm.Tag != null ?
                childForm.Tag.ToString().ToUpper() : "Siswa";
        }

        //private void Form1_Load(object sender, EventArgs e)
        //{
        //}
        private void IconButSiswa_Click_1(object sender, EventArgs e)
        {
            OpenChildForm(new Siswa());
        }

        private void iconButton6_Click_1(object sender, EventArgs e)
        {
            Login frm = new Login();
            frm.Show();
            this.Hide();
        }
    }
}