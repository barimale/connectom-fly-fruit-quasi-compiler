using MathNet.Numerics.LinearAlgebra.Double;
using MathNet.Numerics.Statistics;

namespace Brain.Compilator.Comparators
{
    public static class PearsonSimilarity
    {
        public static double Calculate(Matrix A, Matrix B)
        {
            double[] vA = A.ToColumnMajorArray(); 
            double[] vB = B.ToColumnMajorArray();

            return Correlation.Pearson(vA, vB);
        }
    }
}
