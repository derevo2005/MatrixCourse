namespace MatrixInversion
{
    public class BlockSolver : IMatrixSolver
    {
        
        public string MethodName => "Розбиття на клітки";
        public double[,] Compute(Matrix matrix, out long operationCount)
        {
            operationCount = 0;

            if (matrix.Size <= 2 || matrix.Size % 2 != 0)
                return GaussSolver.InverseGauss(matrix.Data, matrix.Size, out operationCount);

            return InverseBlocks(matrix.Data, matrix.Size, ref operationCount);
        }

        private static double[,] InverseBlocks(double[,] data, int size, ref long ops)
        {
            
            if (size <= 2 || size % 2 != 0)
                return GaussSolver.InverseGauss(data, size, out ops);

            int half = size / 2;

            double[,] A11 = MatrixArithmetic.GetSubMatrix(data, 0,    0,    half);
            double[,] A12 = MatrixArithmetic.GetSubMatrix(data, 0,    half, half);
            double[,] A21 = MatrixArithmetic.GetSubMatrix(data, half, 0,    half);
            double[,] A22 = MatrixArithmetic.GetSubMatrix(data, half, half, half);

            long ops11  = 0;
            double[,] A11inv = GaussSolver.InverseGauss(A11, half, out ops11);
            ops += ops11;

            double[,] A21_A11inv  = MatrixArithmetic.Multiply(A21, A11inv,       half, ref ops);
            double[,] A21_A11_A12 = MatrixArithmetic.Multiply(A21_A11inv, A12,   half, ref ops);
            double[,] S           = MatrixArithmetic.Subtract(A22, A21_A11_A12,  half, ref ops);

            long opsS  = 0;
            double[,] Sinv = GaussSolver.InverseGauss(S, half, out opsS);
            ops += opsS;

            double[,] A11inv_A12 = MatrixArithmetic.Multiply(A11inv, A12, half, ref ops);
            double[,] B12        = MatrixArithmetic.Multiply(A11inv_A12, Sinv, half, ref ops);
            for (int i = 0; i < half; i++)
                for (int j = 0; j < half; j++) { B12[i, j] = -B12[i, j]; ops++; }

            double[,] Sinv_A21 = MatrixArithmetic.Multiply(Sinv, A21_A11inv, half, ref ops);
            double[,] B21      = Sinv_A21;
            for (int i = 0; i < half; i++)
                for (int j = 0; j < half; j++) { B21[i, j] = -B21[i, j]; ops++; }

            double[,] B22 = Sinv;

            double[,] temp  = MatrixArithmetic.Multiply(A11inv_A12, Sinv_A21, half, ref ops);
            
            double[,] B11   = MatrixArithmetic.Add(A11inv, temp, half, ref ops);

            double[,] result = new double[size, size];
            for (int i = 0; i < half; i++)
                for (int j = 0; j < half; j++)
                {
                    result[i,        j       ] = B11[i, j];
                    result[i,        j + half] = B12[i, j];
                    result[i + half, j       ] = B21[i, j];
                    result[i + half, j + half] = B22[i, j];
                }

            return result;
        }
    }
}
