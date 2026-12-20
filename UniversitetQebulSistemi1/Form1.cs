using System;
using System.Linq;
using System.Windows.Forms;

namespace UniversitetQebulSistemi1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string fin = textBox1.Text.Trim().ToUpper();
            string sifre = textBox2.Text.Trim();

            var tapilan = VerilenlerBazasi.Abituriyentler.FirstOrDefault(a => a.FinKod == fin && a.Sifre == sifre);

            if (tapilan == null)
            {
                MessageBox.Show("FİN kod və ya şifrə yanlışdır!", "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            VerilenlerBazasi.CariAbituriyent = tapilan;
            MessageBox.Show($"Xoş gəldiniz, {tapilan.AdSoyad}! Balınız: {tapilan.Bal}", "Giriş uğurlu", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Form2 f2 = new Form2();
            f2.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string ad = textBox3.Text.Trim();
            string fin = textBox4.Text.Trim().ToUpper();
            string sifre = textBox5.Text.Trim();
            string balText = textBox6.Text.Trim();

            if (string.IsNullOrEmpty(ad) || string.IsNullOrEmpty(fin) || string.IsNullOrEmpty(sifre) || string.IsNullOrEmpty(balText))
            {
                MessageBox.Show("Bütün xanaları doldurun!", "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(balText, out int bal) || bal < 0 || bal > 700)
            {
                MessageBox.Show("Bal 0 ilə 700 arasında ədəd olmalıdır!", "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (VerilenlerBazasi.Abituriyentler.Any(a => a.FinKod == fin))
            {
                MessageBox.Show("Bu FİN kod ilə artıq qeydiyyat mövcuddur!", "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Abituriyent yeni = new Abituriyent(ad, fin, sifre, bal);
            VerilenlerBazasi.Abituriyentler.Add(yeni);

            MessageBox.Show("Qeydiyyat uğurla tamamlandı!", "Uğurlu", MessageBoxButtons.OK, MessageBoxIcon.Information);

            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();
            tabControl1.SelectedIndex = 0;
        }
    }
}