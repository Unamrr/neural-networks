namespace MO31_Puhlikova_Mrrr.NeuroNet
{
    class HiddenLayer : Layer
    {
        public HiddenLayer(int non, int nopn, NeuronType nt, string type) : base(non, nopn, nt, type)
        {
        }

        // прямой проход
        public override void Recognize(Network net, Layer nextLayer)
        {
            double[] hidden_out = new double[numofneurons];
            for (int i = 0; i < numofneurons; i++)
                hidden_out[i] = neurons[i].Output;

            nextLayer.Data = hidden_out; // передача входного сигнала на вход следующего слоя
        }

        // обратный проход
        public override double[] BackwardPass(double[] gr_sums)
        {
            double[] gr_sum = new double[numofprevneurons];

            // вычисление градиентных сумм для предыдущего слоя
            for (int j = 0; j < numofprevneurons; j++)
            {
                double sum = 0;
                for (int k = 0; k < numofneurons && k < gr_sums.Length; k++)
                {
                    if (j + 1 < neurons[k].Weights.Length)
                        sum += neurons[k].Weights[j + 1] * neurons[k].Derivative * gr_sums[k];
                }

                gr_sum[j] = sum;
            }

            // цикл коррекции синаптических весов
            //

            for (int i = 0; i < numofneurons && i < gr_sums.Length; i++)
          
            {
                for (int n = 0; n < numofprevneurons + 1 && n < neurons[i].Weights.Length; n++)
                {
                    double deltaw;
                    if (n == 0) // порог
                        deltaw = momentum * lastdeltaweights[i, 0] + learningrate * neurons[i].Derivative * gr_sums[i];
                    else
                        deltaw = momentum * lastdeltaweights[i, n] + learningrate * neurons[i].Inputs[n - 1] * neurons[i].Derivative * gr_sums[i];

                    lastdeltaweights[i, n] = deltaw;
                    neurons[i].Weights[n] += deltaw; // коррекция весов
                }
            }

            return gr_sum;
        }
    }
}
