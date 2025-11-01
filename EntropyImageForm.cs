using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TheoryInfoLab2
{
    public partial class EntropyImageForm : Form
    {

        private Dictionary<int, int> _pixCount = new Dictionary<int, int>();

        private double _total;
        private double _entropy;
        private double _hx = 0;


        public EntropyImageForm(Bitmap map)
        {
            InitializeComponent();
            CalcEntropy(map);
        }


        private void CalcEntropy(Bitmap map)
        {
            _pixCount.Clear();
            for (int y = 0; y < map.Height; y++)
            {
                for (int x = 0; x < map.Width; x++)
                {
                    Color color = map.GetPixel(x, y);
                    int pixel = (int)color.R;

                    if (_pixCount.ContainsKey(pixel))
                        _pixCount[pixel]++;
                    else
                        _pixCount[pixel] = 1;

                }
            }
            _hx = 0;
            _total = map.Height * map.Width;
            int i = 0;
            dataGridView1.RowCount = 2;
            dataGridView1.ColumnCount = _pixCount.Count;
            foreach (var c in _pixCount)
            {
                double p = c.Value / _total;
                _hx += p * Math.Log((1 / p), 2);
                dataGridView1.Rows[0].Cells[i].Value = c.Key;
                dataGridView1.Rows[1].Cells[i].Value = p;
                i++;
            }

            _entropy = _hx * _total;
            FillFields();
        }

        private void FillFields()
        {
            label2.Text = $"Энтропия пикселя - {_hx}";
            label3.Text = $"Энтропия изображения - {_entropy}";
            label4.Text = $"Количество символов - {_total}";


            dataGridView1.Rows[0].HeaderCell.Value = "Символ";
            dataGridView1.Rows[1].HeaderCell.Value = "Частота";
        }

        private void Quit()
        {
            Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Quit();
        }
    }
}
