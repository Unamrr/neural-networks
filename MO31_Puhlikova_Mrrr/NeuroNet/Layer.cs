using System;
using System.IO;
using System.Windows.Forms;

namespace MO31_Puhlikova_Mrrr.NeuroNet
{
    abstract class Layer
    {
        protected string name_Layer;

        string pathDirWeights;

        string pathFileWeights;

        protected int numofneurons;
        protected int numofprevneurons;
        protected const double learningrate = 0.15d;
        protected const double momentum = 0.3d;
        protected double[,] lastdeltaweights;
        protected Neuron[] neurons;

        //свойства
        public double[] Data
        {
            set
            {
                for (int i = 0; i < numofneurons; i++)
                {
                    neurons[i].Activator(value);
                }
            }
        }

        protected Layer(int non, int nopn, NeuronType nt, string nm_Layer)
        {
            numofneurons = non;
            numofprevneurons = nopn;
            neurons = new Neuron[non];
            name_Layer = nm_Layer;

            pathDirWeights = AppDomain.CurrentDomain.BaseDirectory + "memory\\";
            //pathDirWeights = AppDomain.CurrentDomain.BaseDirectory;
            pathFileWeights = pathDirWeights + name_Layer + "_memory.csv";

            lastdeltaweights = new double[non, nopn + 1];
            double[,] Weights;

            if (File.Exists(pathFileWeights))
                Weights = WeightInitialize(MemoryMode.GET, pathFileWeights);
            else
            {
                Directory.CreateDirectory(pathDirWeights);
                Weights = WeightInitialize(MemoryMode.INIT, pathFileWeights);
            }

            for (int i = 0; i < non; i++)
            {
                double[] tmp_weights = new double[nopn + 1];
                for (int j = 0; j < nopn + 1; j++)
                {
                    tmp_weights[j] = Weights[i, j];
                }
                neurons[i] = new Neuron(tmp_weights, nt);
            }
        }

        public double[,] WeightInitialize(MemoryMode mm, string path)
        {
            char[] delim = new char[] { ';', ' ' };
            string tmpStr;
            string[] tmpStrWeights;
            double[,] weights = new double[numofneurons, numofprevneurons + 1];

            switch (mm)
            {
                case MemoryMode.GET:
                    tmpStrWeights = File.ReadAllLines(path);
                    string[] memory_element;
                    for (int i = 0; i < numofneurons; i++)
                    {
                        memory_element = tmpStrWeights[i].Split(delim);
                        for (int j = 0; j < numofprevneurons + 1; j++)
                        {
                            weights[i, j] = double.Parse(memory_element[j].Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture);
                        }
                    }
                    break;

                case MemoryMode.SET:
                    tmpStrWeights = new string[numofneurons];
                    if (!File.Exists(path))
                    {
                        MessageBox.Show("!!!Внимание!!!\nФайл " + name_Layer + "_memory.csv синаптических весов" + "\nНЕ НАЙДЕН!!!\nПосле нажатия кнопки ОК автоматически создатся отсутсвующий файл," +
                            " и все значения весов будут сохранены в нём.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    }

                    for (int i = 0; i < numofneurons; i++)
                    {
                        tmpStr = neurons[i].Weights[0].ToString();
                        for (int j = 1; j < numofprevneurons + 1; j++)
                        {
                            tmpStr += delim[0] + neurons[i].Weights[j].ToString();
                        }
                        tmpStrWeights[i] = tmpStr;
                    }
                    File.WriteAllLines(path, tmpStrWeights);
                    break;

                case MemoryMode.INIT:
                    MessageBox.Show("!!! В Н И М А Н И Е !!!\nФайл " + name_Layer + "_memory.csv синаптических весов " +
                    "\nНЕ НАЙДЕН!!!\nПосле нажатия кнопки ОК автоматически создастся отсутствующий файл, " +
                    "нейросеть вернётся к исходному состоянию <<новорождённости>>, и потребуется обучать её ЗАНОВО.",
                    "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

                    Random random = new Random();
                    double tmpRatio;
                    double tmpShift;
                    double[] tmpArr = new double[numofprevneurons + 1];
                    tmpStrWeights = new string[numofneurons];

                    double targetVariance = 1.0;
                    for (int i = 0; i < numofneurons; i++)
                    {
                        // Генерация случайных значений
                        for (int j = 0; j < numofprevneurons + 1; j++)
                        {
                            tmpArr[j] = random.NextDouble();
                        }

                        // Вычисление среднего арифметического
                        tmpShift = 0.0;

                        for (int j = 0; j < numofprevneurons + 1; j++)
                        {
                            tmpShift += tmpArr[j];
                        }

                        tmpShift /= numofprevneurons + 1;

                        // Вычитание среднего арифметического
                        for (int j = 0; j < numofprevneurons + 1; j++)
                        {
                            tmpArr[j] -= tmpShift;
                        }

                        // Вычисление дисперсии
                        double variance = 0.0;

                        for (int j = 0; j < numofprevneurons + 1; j++)
                        {
                            variance += tmpArr[j] * tmpArr[j];
                        }

                        variance /= numofprevneurons + 1;

                        // Корректировка дисперсии
                        if (variance > 0.0)
                        {
                            tmpRatio = Math.Sqrt(targetVariance / variance);
                        }
                        else
                        {
                            tmpRatio = 0.0;
                        }

                        // Сохранение весов
                        for (int j = 0; j < numofprevneurons + 1; j++)
                        {
                            weights[i, j] = tmpArr[j] * tmpRatio;
                        }

                        // Формирование строки CSV
                        tmpStr = weights[i, 0].ToString(
                            System.Globalization.CultureInfo.InvariantCulture);

                        for (int j = 1; j < numofprevneurons + 1; j++)
                        {
                            tmpStr += ";" + weights[i, j].ToString(
                                System.Globalization.CultureInfo.InvariantCulture);
                        }

                        tmpStrWeights[i] = tmpStr;
                    }

                    File.WriteAllLines(path, tmpStrWeights);
                    break;
            }

            return weights;
        }

        abstract public void Recognize(Network net, Layer nextLayer); //для прямых проходов
        abstract public double[] BackwardPass(double[] stuff); //для обратных
    }
}
