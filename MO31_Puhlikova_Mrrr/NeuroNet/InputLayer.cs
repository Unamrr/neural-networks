using System;
using System.IO;

namespace MO31_Puhlikova_Mrrr.NeuroNet
{
    class InputLayer
    {
        private double[,] trainset;// 100 изображений в обучающей выборке
        private double[,] testset;//10 изображений в тестовой выборке

        //свойства

        public double[,] Trainset { get => trainset; }
        public double[,] Testset { get => testset; }

        //конструктор
        public InputLayer(NetworkMode nm)
        {
            string path = AppDomain.CurrentDomain.BaseDirectory;//
            string[] tmpArrStr; //
            string[] tmpStr; //

            switch (nm)
            {
                case NetworkMode.Train:
                    tmpArrStr = File.ReadAllLines(path + "train.txt");//
                    trainset = new double[tmpArrStr.Length, 16];

                    for(int i =0; i < tmpArrStr.Length; i++)
                    {
                        tmpStr = tmpArrStr[i].Split(' ');

                        for(int j = 0;  j< 16; j++)
                        {
                            trainset[i, j] = double.Parse(tmpStr[j]); //
                        }
                    }
                    break;
                case NetworkMode.Test:
                    tmpArrStr = File.ReadAllLines(path + "test.txt");// тут комм те же самые ток тестовый напиши а не обуч
                    testset = new double[tmpArrStr.Length, 16];

                    for (int i = 0; i < tmpArrStr.Length; i++)
                    {
                        tmpStr = tmpArrStr[i].Split(' ');

                        for (int j = 0; j < 16; j++)
                        {
                            testset[i, j] = double.Parse(tmpStr[j]); //
                        }
                    }
                    break;
                case NetworkMode.Demo:
                    break;
                default:
                    break;
            }


        }
        //ДОПИСАТЬ ДЗ 
        public void Shuffling_Array_Rows(double[,] arr)
        {
            Random random = new Random(1);
            int rows = arr.GetLength(0);   // сколько строк
            int cols = arr.GetLength(1);   // сколько столбцов (16)

            // идём с последней строки к первой
            for (int i = rows - 1; i > 0; i--)
            {
                // выбираем случайную строку j от 0 до i
                int j = random.Next(i + 1);

                // меняем строки i и j местами
                for (int k = 0; k < cols; k++)
                {
                    double tmp = arr[i, k];
                    arr[i, k] = arr[j, k];
                    arr[j, k] = tmp;
                }
            }
        }
    }
    //


}


