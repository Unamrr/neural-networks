using System;

namespace MO31_Puhlikova_Mrrr.NeuroNet
{
    class Network
    {
        private InputLayer input_layer = null;
        private HiddenLayer hidden_layer1 = new HiddenLayer(71, 15, NeuronType.Hidden, nameof(hidden_layer1));
        private HiddenLayer hidden_layer2 = new HiddenLayer(33, 71, NeuronType.Hidden, nameof(hidden_layer2));
        private OutputLayer output_layer = new OutputLayer(10, 33, NeuronType.Output, nameof(output_layer));

        private double[] fact = new double[10];//массив фактического выхода сети
        private double[] e_error_avr; //среднеее значение энергии  ошибки эпохи обучения 
        //свойства

        public double[] Fact { get => fact; }// массив фактического выхода сети
        //среднеее значение энергии  ошибки эпохи обучени
        public double[] E_error_avr { get => e_error_avr; set => e_error_avr = value; }
        //конструктор
        public Network() { }
        //прямой проход сети
        public void ForwardPass(double[] netInput)
        {
            hidden_layer1.Data = netInput;
            hidden_layer1.Recognize(null, hidden_layer2);
            hidden_layer2.Recognize(null, output_layer);
            output_layer.Recognize(this, null);

        }

        //непосредственное обучение
        public void Train(Network net) //допиши комменты
        {
            input_layer = new InputLayer(NetworkMode.Train);//

            int epoches = 8;
            double tmpSumError;
            double[] errors;
            double[] temp_gsums1;
            double[] temp_gsums2;

            e_error_avr = new double[epoches];
            for (int k = 0; k < epoches; k++)
            {
                e_error_avr[k] = 0;
                input_layer.Shuffling_Array_Rows(input_layer.Trainset);
                for (int i = 0; i < input_layer.Trainset.GetLength(0); i++)//
                {
                    double[] tmpTrain = new double[15];
                    for (int j = 0; j < tmpTrain.Length; j++)
                        tmpTrain[j] = input_layer.Trainset[i, j + 1];

                    //запускаем проход
                    ForwardPass(tmpTrain);
                    //выичсл ошибки
                    tmpSumError = 0;
                    errors = new double[fact.Length];
                    for (int x = 0; x < errors.Length; x++)
                    {
                        if (x == input_layer.Trainset[i, 0])
                            errors[x] = 1.0 - fact[x];
                        else
                            errors[x] = -fact[x];

                        tmpSumError += errors[x] * errors[x] / 2;

                    }
                    e_error_avr[k] += tmpSumError / errors.Length;

                    //
                    temp_gsums2 = output_layer.BackwardPass(errors);
                    temp_gsums1 = hidden_layer2.BackwardPass(temp_gsums2);
                    hidden_layer1.BackwardPass(temp_gsums1);
                }
                e_error_avr[k] /= input_layer.Trainset.GetLength(0);

                if (e_error_avr[k] < 0.0015)
                {
                    Array.Resize(ref e_error_avr, k + 1);
                    break;
                }


            }
            input_layer = null;

            //string pathFileWeights = AppDomain.CurrentDomain.BaseDirectory + "memory\\";

            //hidden_layer1.WeightInitialize(MemoryMode.SET, pathFileWeights + nameof(hidden_layer1) + "_memory.csv");
            //hidden_layer2.WeightInitialize(MemoryMode.SET, pathFileWeights + nameof(hidden_layer2) + "_memory.csv");
            //output_layer.WeightInitialize(MemoryMode.SET, pathFileWeights + nameof(output_layer) + "_memory.csv");



            //string pathFileWeights = AppDomain.CurrentDomain.BaseDirectory;
            hidden_layer1.WeightInitialize(MemoryMode.SET, nameof(hidden_layer1) + "_memory.csv");
            hidden_layer2.WeightInitialize(MemoryMode.SET, nameof(hidden_layer2) + "_memory.csv");
            output_layer.WeightInitialize(MemoryMode.SET, nameof(output_layer) + "_memory.csv");


        }
        public void Test() //допиши комменты
        {
            input_layer = new InputLayer(NetworkMode.Test);// инициализация входного слоядля формирования множества тестовых образов

            int epoches = 2;
            double tmpSumError; //временная переменная суммы ошибок
            double[] errors;
            double[] temp_gsums1;
            double[] temp_gsums2;

            e_error_avr = new double[epoches];
            for (int k = 0; k < epoches; k++)
            {
                e_error_avr[k] = 0;
                //input_layer.Shuffling_Array_Rows(input_layer.Testset);
                for (int i = 0; i < input_layer.Testset.GetLength(0); i++)//
                {
                    double[] tmpTest = new double[15];
                    for (int j = 0; j < tmpTest.Length; j++)
                        tmpTest[j] = input_layer.Testset[i, j + 1];

                    //запускаем проход
                    ForwardPass(tmpTest);
                    //выичсл ошибки
                    tmpSumError = 0;
                    errors = new double[fact.Length];
                    for (int x = 0; x < errors.Length; x++)
                    {
                        if (x == input_layer.Testset[i, 0])
                            errors[x] = 1.0 - fact[x];
                        else
                            errors[x] = -fact[x];

                        tmpSumError += errors[x] * errors[x] / 2;

                    }
                    e_error_avr[k] += tmpSumError / errors.Length;


                   
                }
                e_error_avr[k] /= input_layer.Testset.GetLength(0);
                //если ошибка стала меньше 0ю001 решение сошлось обучение завершено
                /*if (e_error_avr[k] < 0.001)
                {
                    Array.Resize(ref e_error_avr, k + 1);
                    break;
                }*/
            }
            input_layer = null;

        }
    }
}
