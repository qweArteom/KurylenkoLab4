using System;
using System.Linq;
using System.Windows.Forms;

namespace KurylenkoLab4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            richTextBox1.Clear();

            double[] arr = textBox1.Text
                .Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(double.Parse)
                .ToArray();

            double maxAbs = arr.Max(x => Math.Abs(x));

            int first = Array.FindIndex(arr, x => x > 0);
            int second = Array.FindIndex(arr, first + 1, x => x > 0);

            double sum = 0;
            if (first != -1 && second != -1)
            {
                for (int i = first + 1; i < second; i++)
                    sum += arr[i];
            }

            var newArr = arr.Where(x => x != 0)
                            .Concat(arr.Where(x => x == 0))
                            .ToArray();

            richTextBox1.AppendText("ОДНОВИМІРНИЙ МАСИВ:\n");
            richTextBox1.AppendText("Макс по модулю: " + maxAbs + "\n");
            richTextBox1.AppendText("Сума між додатніми: " + sum + "\n");
            richTextBox1.AppendText("Новий масив: " + string.Join(" ", newArr) + "\n\n");


            var rows = textBox2.Text
                .Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);

            int n = rows.Length;
            int m = rows[0]
                .Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)
                .Length;

            double[,] matrix = new double[n, m];

            for (int i = 0; i < n; i++)
            {
                var nums = rows[i]
                    .Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                for (int j = 0; j < m; j++)
                {
                    matrix[i, j] = double.Parse(nums[j]);
                }
            }

            double sum2 = matrix[1, 0] + matrix[1, 1];
            double prod = matrix[0, 4] * matrix[1, 4];

            richTextBox1.AppendText("ДВОВИМІРНИЙ МАСИВ:\n");
            richTextBox1.AppendText("Сума (2 рядок): " + sum2 + "\n");
            richTextBox1.AppendText("Добуток (5 стовпець): " + prod + "\n\n");

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                {
                    richTextBox1.AppendText(matrix[i, j] + " ");
                }
                richTextBox1.AppendText("\n");
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}