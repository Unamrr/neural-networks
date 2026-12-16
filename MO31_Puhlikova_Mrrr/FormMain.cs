using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using MO31_Puhlikova_Mrrr.NeuroNet;
using System.IO; // пространство имён для работы с файловой системой

namespace MO31_Puhlikova_Mrrr
{
    public partial class FormMain : Form
    {
        private double[] inputPixels; // Массив входных данных
        private Network network; // объявление нейросети

        public FormMain()
        {
            InitializeComponent();
            inputPixels = new double[15];
            network = new Network();
        }

        private void button_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            if (btn.BackColor == Color.White)
            {
                btn.BackColor = Color.Black;
                inputPixels[btn.TabIndex] = 1d;
            }
            else
            {
                btn.BackColor = Color.White;
                inputPixels[btn.TabIndex] = 0d;
            }
        }

        // сохранить в файл ОБУЧАЮЩИЙ пример
        private void ButtonSaveTrainSample_Click(object sender, EventArgs e)
        {
            string path = AppDomain.CurrentDomain.BaseDirectory + "train.txt";
            string tmpStr = numericUpDown_NecessaryOutput.Value.ToString();

            for (int i = 0; i < inputPixels.Length; i++)
            {
                tmpStr += " " + inputPixels[i].ToString();
            }
            tmpStr += "\n"; // переход на новую строку текста

            File.AppendAllText(path, tmpStr);
        }

        // сохранить в файл ТЕСТОВЫЙ пример
        private void ButtonSaveTestSample_Click(object sender, EventArgs e)
        {
            string path = AppDomain.CurrentDomain.BaseDirectory + "test.txt";
            string tmpStr = numericUpDown_NecessaryOutput.Value.ToString();

            for (int i = 0; i < inputPixels.Length; i++)
            {
                tmpStr += " " + inputPixels[i].ToString();
            }
            tmpStr += "\n"; // переход на новую строку текста

            File.AppendAllText(path, tmpStr);
        }

        private void recognizebutton_Click(object sender, EventArgs e)
        {
            network.ForwardPass(inputPixels);

            label_Output.Text = network.Fact.ToList().IndexOf(network.Fact.Max()).ToString();

            label_Probability.Text = (100 * network.Fact.Max()).ToString("0.00") + "%";
        }

        private void label_Probability_Click(object sender, EventArgs e)
        {

        }

        private void button_Recogn_Click(object sender, EventArgs e)
        {
            network.ForwardPass(inputPixels);
            label_Output.Text = network.Fact.ToList().IndexOf(network.Fact.Max()).ToString();
            label_Probability.Text = (100 * network.Fact.Max()).ToString("0.00") + "%";
        }

        private void buttonTrain_Click(object sender, EventArgs e)
        {
            chart_Eavr.Series[0].Points.Clear();
            network.Train(network);//network.Train(network); было так

            for (int i = 0; i < network.E_error_avr.Length; i++)
            {
                chart_Eavr.Series[0].Points.AddY(network.E_error_avr[i]);
            }

            MessageBox.Show("Обучение успешно завершено.", "Иформация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void button_Testing_Click(object sender, EventArgs e)
        {
            network.Test();

            for (int i = 0; i < network.E_error_avr.Length; i++)
            {
                chart_Eavr.Series[0].Points.AddY(network.E_error_avr[i]);
            }

            MessageBox.Show("Тестирование успешно завершено.", "Иформация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
