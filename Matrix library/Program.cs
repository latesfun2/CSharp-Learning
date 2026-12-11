using System;

namespace CSharp_Learning
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var A = new Matrix();
            A.Read();
            
            A.TranspositionMatrix().Write();
        }
    }

    class Matrix
    {
        public double[,] matrix;
        
        public void Read()
        {
            string[] xy = Console.ReadLine().Split(' ');
            matrix = new double[int.Parse(xy[0]), int.Parse(xy[1])];

            for (int i = 0; i < int.Parse(xy[0]); i++)
            {
                string[] x = Console.ReadLine().Split(' ');
                for (int j = 0; j < int.Parse(xy[1]); j++)
                {
                    matrix[i, j] = double.Parse(x[j]);
                }
            }
        }

        public void Write()
        {
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0;j < matrix.GetLength(1); j++)
                {
                    if (j > 0) Console.Write(" " + matrix[i, j]);
                    else Console.Write(matrix[i, j]);
                }
                Console.WriteLine();
            }
        }

        public Matrix Multiply(double n)
        {
            double[,] result = new double[matrix.GetLength(0), matrix.GetLength(1)];
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    result[i, j] = matrix[i, j] * n;
                }                
            }
            return new Matrix { matrix = result };
        }

        public Matrix Sum(Matrix other)
        {
            double[,] result = new double[matrix.GetLength(0), matrix.GetLength(1)];
            if (matrix.GetLength(0) == other.matrix.GetLength(0) && matrix.GetLength(1) == other.matrix.GetLength(1))
            {
                for (int i = 0; i < matrix.GetLength(0); i++)
                {
                    for (int j = 0; j < matrix.GetLength(1); j++)
                    {
                        result[i, j] = matrix[i, j] + other.matrix[i, j];
                    }
                }
                return new Matrix { matrix = result };
            }
            else
            {
                Console.WriteLine("Эти матрицы нельзя складывать так как они разного размера");
                return new Matrix { matrix = result };
            }
        }

        public Matrix MultiplyMatrix(Matrix other)
        {
            double[,] result = new double[matrix.GetLength(0), other.matrix.GetLength(1)];
            if (matrix.GetLength(1) == other.matrix.GetLength(0))
            {
                for (int i = 0; i < matrix.GetLength(0); i++)
                {
                    for (int j = 0; j < other.matrix.GetLength(1); j++)
                    {
                        double sum = 0;
                        for (int k = 0; k < matrix.GetLength(1); k++)
                            sum += matrix[i, k] * other.matrix[k, j];
                        result[i, j] = sum;
                    }
                }
                return new Matrix { matrix = result };
            }
            else
            {
                Console.WriteLine("Количество строк первой матрицы не совпадает с количеством столбцов второй матрицы");
                return new Matrix { matrix = result };
            }
        }

        public Matrix TranspositionMatrix()
        {
            double[,] result = new double[matrix.GetLength(1), matrix.GetLength(0)];
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    result[j, i] = matrix[i, j];
                }
            }
            return new Matrix { matrix = result };
        }
    }
}
