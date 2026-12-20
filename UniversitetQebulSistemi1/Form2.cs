using System;
using System.Linq;
using System.Windows.Forms;

namespace UniversitetQebulSistemi1
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            if (VerilenlerBazasi.CariAbituriyent != null)
            {
                label1.Text = $"Xoş gəldiniz: {VerilenlerBazasi.CariAbituriyent.AdSoyad} | Bal: {VerilenlerBazasi.CariAbituriyent.Bal}";
            }

            listBox1.Items.Clear();
            foreach (var ixtisas in VerilenlerBazasi.Ixtisaslar)
            {
                listBox1.Items.Add(ixtisas);
            }

            listBox2.Items.Clear();
            if (VerilenlerBazasi.CariAbituriyent != null)
            {
                foreach (var secilen in VerilenlerBazasi.CariAbituriyent.SecilenIxtisaslar)
                {
                    listBox2.Items.Add(secilen);
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem is Ixtisas secilen && VerilenlerBazasi.CariAbituriyent != null)
            {
                if (!VerilenlerBazasi.CariAbituriyent.SecilenIxtisaslar.Contains(secilen))
                {
                    VerilenlerBazasi.CariAbituriyent.SecilenIxtisaslar.Add(secilen);
                    listBox2.Items.Add(secilen);
                }
                else
                {
                    MessageBox.Show("Bu ixtisası artıq seçmisiniz!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show("Zəhmət olmasa siyahıdan bir ixtisas seçin!", "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            var abituriyent = VerilenlerBazasi.CariAbituriyent;
            if (abituriyent == null) return;

            if (abituriyent.SecilenIxtisaslar.Count == 0)
            {
                MessageBox.Show("Əvvəlcə ən azı bir ixtisas seçin!", "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            
            var qebulIxtisas = abituriyent.SecilenIxtisaslar.FirstOrDefault(i => abituriyent.Bal >= i.KecidBali && i.YerSayi > 0);

            if (qebulIxtisas != null)
            {
                abituriyent.QebulOlduguIxtisas = qebulIxtisas;
                qebulIxtisas.YerSayi--;
                MessageBox.Show($"Təbriklər! Siz '{qebulIxtisas.Ad}' ixtisasına qəbul oldunuz!", "Qəbul Nəticəsi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Form2_Load(sender, e); 
            }
            else
            {
                MessageBox.Show("Təəssüf ki, seçdiyiniz ixtisaslara balınız və ya boş yer sayı çatmadı.", "Qəbul Nəticəsi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            VerilenlerBazasi.CariAbituriyent = null;
            Form1 f1 = new Form1();
            f1.Show();
            this.Close();
        }
    }
}