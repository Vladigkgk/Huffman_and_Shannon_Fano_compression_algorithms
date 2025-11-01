using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TheoryInfoLab2
{
    public partial class EntropyTextForm : Form
    {
        private Dictionary<char, double> _charCount = new Dictionary<char, double>();
        private Dictionary<char, double> _charCountFrame = new Dictionary<char, double>();
        private int _total;
        private double _entropy;
        private double _hx = 0;
        private double _h3 = 0;
        private double _h4 = 0;

        public EntropyTextForm(string text)
        {
            InitializeComponent();
            CalcEntropy(text);
        }

        private void CalcEntropy(string text)
        {
            int frameCount = 0;
            _charCount?.Clear();            
            _total = text.Length;
            text = text.ToLower();
            foreach (char c in text)
            {
                Console.WriteLine(c);
                if (_charCount.ContainsKey(c))
                    _charCount[c]++;
                else
                    _charCount.Add(c, 1);

                if (frameCount < 1000)
                {
                    if (_charCountFrame.ContainsKey(c))
                        _charCountFrame[c]++;
                    else
                        _charCountFrame.Add(c, 1);

                    frameCount++;
                }
            }

            foreach (var c in _charCount.Values)
            {
                double p = c / _total;
                _hx += p * Math.Log((1 / p), 2);
            }
            int i = 0;
            dataGridView1.RowCount = 2;
            dataGridView1.ColumnCount = _charCount.Count;
            foreach (var c in _charCountFrame)
            {
                double p = c.Value / _total;
                _h3 += p * Math.Log((1 / p), 2);
                dataGridView1.Rows[0].Cells[i].Value = c.Key;
                dataGridView1.Rows[1].Cells[i].Value = p;
                i++;
            }

            _entropy = _hx * _total;
            _h4 = _h3 * (_total / 1000);
            FillFields();
        }

        private void FillFields()
        {
            label2.Text = $"Энтропия символа - {_hx}";
            label3.Text = $"Общая энтропия - {_entropy}";
            label4.Text = $"Энтропия фрагмента - {_h3}";
            label5.Text = $"Энтропия фрагментов - {_h4}";
            label6.Text = $"Количество символов - {_total}";

            dataGridView1.Rows[0].HeaderCell.Value = "Символ";
            dataGridView1.Rows[1].HeaderCell.Value = "Частота";
            foreach (var pair in _charCount)
            {
                
            }
        }

        private void Quit()
        {
            this.Close();
        }

        private void QuitButton_Click(object sender, EventArgs e)
        {
            Quit();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            /*Dictionary<object, object> dict = new Dictionary<object, object>();
            foreach (var c in _charCount)
            {
                dict.Add(c, 1);
            }
            var form = new ResultVeiwForm(dict);
            form.ShowDialog();*/
        }
    }
}
