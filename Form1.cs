using System;
using System.Drawing;
using System.Windows.Forms;

namespace ComboBox_İcine_Tum_Renkleri_Doldurma___Form_Rengi_Degistirme
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Sondaki noktalı virgül (;) kaldırıldı
            foreach (System.Reflection.PropertyInfo prop in typeof(Color).GetProperties())
            {
                if (prop.PropertyType.FullName == "System.Drawing.Color")
                {
                    comboBox1.Items.Add(prop.Name);
                }
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            // ComboBox'tan bir renk seçildiğinde formun arka plan rengini değiştirir
            if (comboBox1.SelectedItem != null)
            {
                string secilenRenk = comboBox1.SelectedItem.ToString();
                this.BackColor = Color.FromName(secilenRenk);
            }
        }
    }
}
