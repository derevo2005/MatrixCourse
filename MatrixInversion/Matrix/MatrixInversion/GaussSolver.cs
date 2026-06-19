using System;

namespace MatrixInversion
{
    public class GaussSolver : IMatrixSolver
    {
        
        public string MethodName => "Метод Гауса";
        public double[,] Compute(Matrix matrix, out long operationCount)
        {
            return InverseGauss(matrix.Data, matrix.Size, out operationCount);
        }

        internal static double[,] InverseGauss(double[,] data, int n, out long operationCount)
        {
            operationCount = 0;

            double[,] temp   = new double[n, n];
            double[,] result = new double[n, n];

            for (int i = 0; i < n; i++)
                for (int j = 0; j < n; j++)
                {
                    temp[i, j]   = data[i, j];
                    result[i, j] = (i == j) ? 1.0 : 0.0;
                }

            for (int i = 0; i < n; i++)
            {
                
                double maxElement = Math.Abs(temp[i, i]);
                int    maxRow     = i;

                for (int k = i + 1; k < n; k++)
                {
                    if (Math.Abs(temp[k, i]) > maxElement)
                    {
                        maxElement = Math.Abs(temp[k, i]);
                        maxRow     = k;
                    }
                }

                if (maxRow != i)
                {
                    for (int k = 0; k < n; k++)
                    {
                        (temp[maxRow, k],   temp[i, k])   = (temp[i, k],   temp[maxRow, k]);
                        (result[maxRow, k], result[i, k]) = (result[i, k], result[maxRow, k]);
                    }
                }

                double pivot = temp[i, i];

                if (Math.Abs(pivot) < 1e-10)
                    throw new InvalidOperationException(
                        "Матриця вироджена (визначник дорівнює нулю). Оберненої матриці не існує.");

                for (int j = 0; j < n; j++)
                {
                    temp[i, j]   /= pivot;
                    result[i, j] /= pivot;
                    operationCount += 2;
                }

                for (int k = i + 1; k < n; k++)
                {
                    double factor = temp[k, i];
                    for (int j = 0; j < n; j++)
                    {
                        temp[k, j]   -= factor * temp[i, j];
                        result[k, j] -= factor * result[i, j];
                        operationCount += 4;
                    }
                }
            }

            for (int i = n - 1; i >= 0; i--)
            {
                for (int k = i - 1; k >= 0; k--)
                {
                    double factor = temp[k, i];
                    for (int j = 0; j < n; j++)
                    {
                        temp[k, j]   -= factor * temp[i, j];
                        result[k, j] -= factor * result[i, j];
                        operationCount += 4;
                    }
                }
            }

            return result;
        }
    }
}
