namespace MatrixInversion
{
    public static class MatrixArithmetic
    {
        
        public static double[,] Add(double[,] A, double[,] B, int size, ref long ops)
        {
            double[,] result = new double[size, size];
            for (int i = 0; i < size; i++)
                for (int j = 0; j < size; j++)
                {
                    result[i, j] = A[i, j] + B[i, j];
                    ops++;
                }
            return result;
        }

        public static double[,] Subtract(double[,] A, double[,] B, int size, ref long ops)
        {
            double[,] result = new double[size, size];
            for (int i = 0; i < size; i++)
                for (int j = 0; j < size; j++)
                {
                    result[i, j] = A[i, j] - B[i, j];
                    ops++;
                }
            return result;
        }

        public static double[,] Multiply(double[,] A, double[,] B, int size, ref long ops)
        {
            double[,] result = new double[size, size];
            for (int i = 0; i < size; i++)
                for (int j = 0; j < size; j++)
                {
                    result[i, j] = 0;
                    for (int k = 0; k < size; k++)
                    {
                        result[i, j] += A[i, k] * B[k, j];
                        ops += 2; 
                    }
                }
            return result;
        }

        public static double[,] GetSubMatrix(double[,] matrix, int startRow, int startCol, int size)
        {
            double[,] result = new double[size, size];
            for (int i = 0; i < size; i++)
                for (int j = 0; j < size; j++)
                    result[i, j] = matrix[startRow + i, startCol + j];
            return result;
        }
    }
}
