namespace MatrixInversion
{
    public interface IMatrixSolver
    {
        string MethodName { get; }
        double[,] Compute(Matrix matrix, out long operationCount);
    }
}
