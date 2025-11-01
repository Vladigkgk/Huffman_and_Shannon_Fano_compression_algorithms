using System;
using System.Drawing;
using System.Windows.Forms;
using TheoryInfoLab2.Encryption.ShannonFano;

namespace TheoryInfoLab2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            OpenFileButton.Click += OpenFileButton_Click;
            EntropyTextButton.Click += EntropyTextButton_Click;
        }

        private void EntropyTextButton_Click(object sender, EventArgs e)
        {
            var haffmanForm = new HaffmanForm(TextBox.Text);
            haffmanForm.ShowDialog();
        }

        private void OpenFileButton_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "(*.txt)|*.txt";

            if (openFileDialog1.ShowDialog() == DialogResult.Cancel)
                return;

            string filename = openFileDialog1.FileName;
            string fileText = System.IO.File.ReadAllText(filename);
            TextBox.Text = fileText;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var haffmanForm = new ShannonFanoForm(TextBox.Text);
            haffmanForm.ShowDialog();
        }
    }
}
