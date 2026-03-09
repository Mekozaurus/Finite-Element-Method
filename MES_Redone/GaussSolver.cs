using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MES_Redone
{
    public static class GaussSolver
    {
        public static double[] Solve(double[,] matrix, double[] vector)
        {
            int n = vector.Length;
            double[,] a = (double[,])matrix.Clone();
            double[] b = (double[])vector.Clone();

            for (int k = 0; k < n; k++)
            {
                int max = k;
                for (int i = k + 1; i < n; i++)
                {
                    if (Math.Abs(a[i, k]) > Math.Abs(a[max, k])) max = i;
                }

                for (int j = k; j < n; j++)
                {
                    double temp = a[k, j];
                    a[k, j] = a[max, j];
                    a[max, j] = temp;
                }
                double t = b[k]; b[k] = b[max]; b[max] = t;

                for (int i = k + 1; i < n; i++)
                {
                    double factor = a[i, k] / a[k, k];
                    b[i] -= factor * b[k];
                    for (int j = k; j < n; j++)
                    {
                        a[i, j] -= factor * a[k, j];
                    }
                }
            }


            double[] x = new double[n];
            for (int i = n - 1; i >= 0; i--)
            {
                double sum = 0.0;
                for (int j = i + 1; j < n; j++)
                {
                    sum += a[i, j] * x[j];
                }
                x[i] = (b[i] - sum) / a[i, i];
            }
            return x;
        }
    }
}
