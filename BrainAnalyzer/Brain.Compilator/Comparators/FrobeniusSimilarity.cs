using MathNet.Numerics.LinearAlgebra.Double;

namespace Brain.Compilator.Comparators
{
    public static class FrobeniusSimilarity
    {
        public static double Calculate(Matrix A, Matrix B)
        {
            return (A - B).FrobeniusNorm();
        }
    }
}
