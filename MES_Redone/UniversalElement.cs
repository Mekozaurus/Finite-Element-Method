using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MES_Redone
{
    public class UniversalElement
    {
        private int n_1d_points;
        private int npc;

        // wspolrzedne xi i eta punktow calkowania 1D
        public double[] xi_nodes { get; private set; }
        public double[] eta_nodes { get; private set; }
        public double[] weights { get; private set; }
        public double[,] dn_dxi { get; private set; }
        public double[,] dn_deta { get; private set; }
        public double[,] N { get; private set; }

        public List<Surface> SurfaceList { get; set; } = new List<Surface>();


        public UniversalElement(int n1dpoints)
        {
            n_1d_points = n1dpoints;
            npc = GlobalData.npc;

            xi_nodes = new double[npc];
            eta_nodes = new double[npc];
            weights = new double[npc];

            dn_dxi = new double[npc, 4];
            dn_deta = new double[npc, 4];

            CalculateUniversalElement();
            CalculateSurfaceData();
        }

        private void CalculateUniversalElement()
        {
            double[] nodes1d;
            double[] weights1d;
            N = new double[npc, 4];

            Gauss.GetGaussPoints(n_1d_points, out nodes1d, out weights1d);

            int pcIndex = 0;

            for (int i = 0; i < n_1d_points; ++i)
            {
                for (int j = 0; j < n_1d_points; ++j)
                {
                    double xi = nodes1d[j];
                    double eta = nodes1d[i];
                    xi_nodes[pcIndex] = xi;
                    eta_nodes[pcIndex] = eta;
                    weights[pcIndex] = weights1d[i] * weights1d[j];

                    //funkcje ksztaltu

                    N[pcIndex, 0] = 0.25 * (1.0 - xi) * (1.0 - eta);
                    N[pcIndex, 1] = 0.25 * (1.0 + xi) * (1.0 - eta);
                    N[pcIndex, 2] = 0.25 * (1.0 + xi) * (1.0 + eta);
                    N[pcIndex, 3] = 0.25 * (1.0 - xi) * (1.0 + eta);

                    // N1 
                    dn_dxi[pcIndex, 0] = -0.25 * (1.0 - eta);
                    dn_deta[pcIndex, 0] = -0.25 * (1.0 - xi);

                    // N2 
                    dn_dxi[pcIndex, 1] = 0.25 * (1.0 - eta);
                    dn_deta[pcIndex, 1] = -0.25 * (1.0 + xi);

                    // N3 
                    dn_dxi[pcIndex, 2] = 0.25 * (1.0 + eta);
                    dn_deta[pcIndex, 2] = 0.25 * (1.0 + xi);

                    // N4
                    dn_dxi[pcIndex, 3] = -0.25 * (1.0 + eta);
                    dn_deta[pcIndex, 3] = 0.25 * (1.0 - xi);

                    pcIndex++;
                }
            }
        }



        public class Surface
        {
            public double[] Weights1d { get; set; } = new double[GlobalData.n_1D_points];
            public double[,] N_values { get; set; } = new double[GlobalData.n_1D_points, 4];

        }

        private void CalculateSurfaceData()
        {
            double[] nodes1d;
            double[] weights1d;
            Gauss.GetGaussPoints(n_1d_points, out nodes1d, out weights1d);

            for (int i = 0; i < 4; i++)
            {
                SurfaceList.Add(new Surface());
                SurfaceList[i].Weights1d = weights1d;
            }

            for (int pc = 0; pc < n_1d_points; pc++)
            {
                double t = nodes1d[pc];

                // Bok 1 (eta = -1, węzły 1-2):
                SurfaceList[0].N_values[pc, 0] = 0.5 * (1.0 - t); // N1
                SurfaceList[0].N_values[pc, 1] = 0.5 * (1.0 + t); // N2

                // Bok 2 (xi = 1, węzły 2-3):
                SurfaceList[1].N_values[pc, 1] = 0.5 * (1.0 - t); // N2 
                SurfaceList[1].N_values[pc, 2] = 0.5 * (1.0 + t); // N3

                // Bok 3 (eta = 1, węzły 3-4):
                SurfaceList[2].N_values[pc, 2] = 0.5 * (1.0 + t); // N3
                SurfaceList[2].N_values[pc, 3] = 0.5 * (1.0 - t); // N4

                // Bok 4 (xi = -1, węzły 4-1):
                SurfaceList[3].N_values[pc, 3] = 0.5 * (1.0 + t); // N4 
                SurfaceList[3].N_values[pc, 0] = 0.5 * (1.0 - t); // N1
            }
        }

    }
}
