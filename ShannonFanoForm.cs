using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using TheoryInfoLab2.Encryption.Haffman;
using TheoryInfoLab2.Encryption.ShannonFano;

namespace TheoryInfoLab2
{
    public partial class ShannonFanoForm : Form
    {
        private string _message;
        private string _code;
        private Dictionary<char, int> _wordFrequence;

        private ShannonFanoTree _haffmanTree;
        public ShannonFanoForm(string message)
        {
            InitializeComponent();

            _message = message;
            _wordFrequence = CreateWordFrequence(message);
            _haffmanTree = new ShannonFanoTree(_wordFrequence);

            Encode();

            Calc();
        }

        private Dictionary<char, int> CreateWordFrequence(string message)
        {
            Dictionary<char, int> fr = new Dictionary<char, int>();

            foreach (char ch in message)
            {
                if (fr.ContainsKey(ch))
                    fr[ch]++;
                else
                    fr[ch] = 1;
            }

            return fr;
        }

        private void Encode()
        {
            _code = _haffmanTree.Encode(_message);
            richTextBox1.Text = _code;
        }

        private void Decode()
        {
            string decode = _haffmanTree.Decode2(_code);
            richTextBox1.Text = decode;
        }

        private void Calc()
        {
            var sizeMes = Encoding.UTF8.GetByteCount(_message);
            var sizeCode = _code.Length / 8;

            var lengthMes = _message.Length;
            var lengthCode = _code.Length;

            label2.Text = $"Был объем: {sizeMes}, Стал объем {sizeCode}";
            label3.Text = $"Была длина: {lengthMes}, Стала длина {lengthCode}";

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Decode();
        }
    }
}
