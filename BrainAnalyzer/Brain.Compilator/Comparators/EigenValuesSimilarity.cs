using MathNet.Numerics.LinearAlgebra.Double;

namespace Brain.Compilator.Comparators
{
    public static class EigenValuesSimilarity
    {
        public static double Calculate(Matrix A, Matrix B)
        {
            var eigenA = A.Evd();
            var eigenB = B.Evd();
            var eigenValuesA = eigenA.EigenValues;
            var eigenValuesB = eigenB.EigenValues;
            var similarity = 0.0;
            for (int i = 0; i < Math.Min(eigenValuesA.Count, eigenValuesB.Count); i++)
            {
                similarity += Math.Abs(eigenValuesA[i].Real - eigenValuesB[i].Real);
            }

            return similarity;
        }
    }
}
