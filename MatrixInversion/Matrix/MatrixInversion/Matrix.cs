using System;

namespace MatrixInversion
{
    public class Matrix
    {
        
        private double[,] _data;
        public double[,] Data => _data;
        public int Size { get; private set; }

        public Matrix(int size)
        {
            Size  = size;
            _data = new double[size, size];
        }

        public double GetElement(int row, int col) => _data[row, col];
        public void SetElement(int row, int col, double value)
        {
            _data[row, col] = value;
        }
        public void FillRandom()
        {
            Random random = new Random();
            for (int i = 0; i < Size; i++)
                for (int j = 0; j < Size; j++)
                    _data[i, j] = random.Next(-10, 11);
        }
    }
}
