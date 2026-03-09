using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MES_Redone
{
    public class Gauss
    {
        public static void GetGaussPoints(int n, out double[] nodes, out double[] weights)
        {
            switch (n)
            {
                case 1:
                    nodes = new double[] { 0.0 };
                    weights = new double[] { 2.0 };
                    break;
                case 2:
                    nodes = new double[] { -1.0 / Math.Sqrt(3.0), 1.0 / Math.Sqrt(3.0) };
                    weights = new double[] { 1.0, 1.0 };
                    break;
                case 3:
                    nodes = new double[] { -Math.Sqrt(3.0 / 5.0), 0.0, Math.Sqrt(3.0 / 5.0) };
                    weights = new double[] { 5.0 / 9.0, 8.0 / 9.0, 5.0 / 9.0 };
                    break;
                case 4:
                    nodes = new double[] {
                    -Math.Sqrt((3.0 + 2.0 * Math.Sqrt(6.0 / 5.0)) / 7.0),
                    -Math.Sqrt((3.0 - 2.0 * Math.Sqrt(6.0 / 5.0)) / 7.0),
                    Math.Sqrt((3.0 - 2.0 * Math.Sqrt(6.0 / 5.0)) / 7.0),
                    Math.Sqrt((3.0 + 2.0 * Math.Sqrt(6.0 / 5.0)) / 7.0)
                                                                        };
                    weights = new double[] {
                    (18.0 - Math.Sqrt(30.0)) / 36.0,
                    (18.0 + Math.Sqrt(30.0)) / 36.0,
                    (18.0 + Math.Sqrt(30.0)) / 36.0,
                    (18.0 - Math.Sqrt(30.0)) / 36.0
                                                 };
                    break;

                default:
                    throw new ArgumentException("Nieobsługiwana liczba punktów Gaussa (1-3).");
            }
        }


        public static double Gauss1D(Func<double, double> f, int points, double a = -1, double b = 1)
        {
            double[] Xi_nodes, weights;

            switch (points)
            {
                case 1:
                    Xi_nodes = new double[] { 0.0 };
                    weights = new double[] { 2.0 };
                    break;

                case 2:
                    Xi_nodes = new double[] { -1.0 / Math.Sqrt(3.0), 1.0 / Math.Sqrt(3.0) };
                    weights = new double[] { 1.0, 1.0 };
                    break;

                case 3:
                    Xi_nodes = new double[] { -Math.Sqrt(3.0 / 5.0), 0.0, Math.Sqrt(3.0 / 5.0) };
                    weights = new double[] { 5.0 / 9.0, 8.0 / 9.0, 5.0 / 9.0 };
                    break;

                default:
                    throw new ArgumentException("Niepoprawna liczba punktów (obsługiwane: 1, 2 lub 3).");
            }

            // mapowanie z [-1,1] do [a,b] 
            double xm = 0.5 * (a + b);
            double xr = 0.5 * (b - a); // Jacobian: dx/dXi = (b-a)/2

            double sum = 0;
            for (int i = 0; i < Xi_nodes.Length; i++)
            {
                double x = xm + xr * Xi_nodes[i];
                sum += weights[i] * f(x);
            }

            return xr * sum;
        }


        public static double Gauss2D(Func<double, double, double> f, int points, double ax = -1, double bx = 1, double ay = -1, double by = 1)
        {
            double[] Xi_nodes, weights;

            switch (points)
            {
                case 1:
                    Xi_nodes = new double[] { 0.0 };
                    weights = new double[] { 2.0 };
                    break;

                case 2:
                    Xi_nodes = new double[] { -1.0 / Math.Sqrt(3.0), 1.0 / Math.Sqrt(3.0) };
                    weights = new double[] { 1.0, 1.0 };
                    break;

                case 3:
                    Xi_nodes = new double[] { -Math.Sqrt(3.0 / 5.0), 0.0, Math.Sqrt(3.0 / 5.0) };
                    weights = new double[] { 5.0 / 9.0, 8.0 / 9.0, 5.0 / 9.0 };
                    break;

                default:
                    throw new ArgumentException("Niepoprawna liczba punktów (obsługiwane: 1, 2 lub 3).");
            }

            double xm = 0.5 * (ax + bx);
            double xr = 0.5 * (bx - ax); // dx/dKsi
            double ym = 0.5 * (ay + by);
            double yr = 0.5 * (by - ay); // dy/dEta

            double sum = 0;
            for (int i = 0; i < Xi_nodes.Length; i++)
            {
                double xi = xm + xr * Xi_nodes[i];
                for (int j = 0; j < Xi_nodes.Length; j++)
                {
                    double yj = ym + yr * Xi_nodes[j];
                    sum += weights[i] * weights[j] * f(xi, yj);
                }
            }

            return xr * yr * sum; 
        }


    }
}
