using System;
using System.Windows.Forms;

namespace form_lomba
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            btnSubmit.Click += btnSubmit_Click;
            btnClear.Click += btnClear_Click;
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            // Validasi apakah semua field sudah diisi
            if (tbFullName.Text == "")
            {
                MessageBox.Show("Nama lengkap harus diisi!");
                return;
            }

            if (tbSchool.Text == "")
            {
                MessageBox.Show("Nama sekolah harus diisi!");
                return;
            }

            if (cbGrade.Text == "")
            {
                MessageBox.Show("Grade harus dipilih!");
                return;
            }

            if (cmbCategory.Text == "")
            {
                MessageBox.Show("Kategori harus dipilih!");
                return;
            }

            // Membuat pesan dengan semua informasi yang diisi
            string message = "Data Peserta Lomba:\n\n";
            message = message + "Nama Lengkap: " + tbFullName.Text + "\n";
            message = message + "Sekolah: " + tbSchool.Text + "\n";
            message = message + "Grade: " + cbGrade.Text + "\n";
            message = message + "Kategori: " + cmbCategory.Text + "\n";
            message = message + "Tanggal Lahir: " + dtpDateofBirth.Value.ToShortDateString();

            MessageBox.Show(message, "Data Peserta");
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            // Mengosongkan semua TextBox
            tbFullName.Text = "";
            tbSchool.Text = "";

            // Reset ComboBox ke kondisi awal
            cbGrade.Text = "";
            cmbCategory.Text = "";

            // Reset DateTimePicker ke tanggal hari ini
            dtpDateofBirth.Value = DateTime.Now;

            MessageBox.Show("Semua data telah dikosongkan!");
        }
    }
}