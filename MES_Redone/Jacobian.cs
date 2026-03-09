using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MES_Redone
{
    public class Jacobian
    {
        public double[,] J = new double[2, 2];
        public double[,] J1 = new double[2, 2];
        public double detJ;

        public double[] dn_dx { get; private set; } = new double[4];
        public double[] dn_dy { get; private set; } = new double[4];

        public Jacobian(UniversalElement UniversalElement, int pcIndex, List<Node> elementNodes)
        {
            J[0, 0] = J[0, 1] = J[1, 0] = J[1, 1] = 0.0;
            J1[0, 0] = J1[0, 1] = J1[1, 0] = J1[1, 1] = 0.0;

            for (int i = 0; i < 4; i++) //petla po 4 funkcjach kształtu
            {
                double dn_dxi_i = UniversalElement.dn_dxi[pcIndex, i];
                double dn_deta_i = UniversalElement.dn_deta[pcIndex, i];
                double nodeX_i = elementNodes[i].X;
                double nodeY_i = elementNodes[i].Y;

                //pochodne wzgledem Xi
                J[0, 0] += dn_dxi_i * nodeX_i;
                J[0, 1] += dn_dxi_i * nodeY_i;

                //pochodne wzgledem Eta
                J[1, 0] += dn_deta_i * nodeX_i;
                J[1, 1] += dn_deta_i * nodeY_i;
            }

            detJ = J[0, 0] * J[1, 1] - J[0, 1] * J[1, 0];

            double invDetJ = 1.0 / detJ;

            J1[0, 0] = invDetJ * J[1, 1];
            J1[0, 1] = -invDetJ * J[0, 1];
            J1[1, 0] = -invDetJ * J[1, 0];
            J1[1, 1] = invDetJ * J[0, 0];
        }

        //drugi konstruktor jest po to, żeby policzyc dn/dx i dn/dy bez mordowania sie ze zmianą wszystkiego w kodzie 
        public Jacobian(UniversalElement UniversalElement, int pcIndex, List<Node> elementNodes, bool calculateGlobalDerivatives)
        {
            J[0, 0] = J[0, 1] = J[1, 0] = J[1, 1] = 0.0;
            J1[0, 0] = J1[0, 1] = J1[1, 0] = J1[1, 1] = 0.0;

            for (int i = 0; i < 4; i++) //petla po 4 funkcjach kształtu
            {
                double dn_dxi_i = UniversalElement.dn_dxi[pcIndex, i];
                double dn_deta_i = UniversalElement.dn_deta[pcIndex, i];
                double nodeX_i = elementNodes[i].X;
                double nodeY_i = elementNodes[i].Y;

                // Pochodne względem Xi
                J[0, 0] += dn_dxi_i * nodeX_i;
                J[0, 1] += dn_dxi_i * nodeY_i;

                //Pochodne względem Eta
                J[1, 0] += dn_deta_i * nodeX_i;
                J[1, 1] += dn_deta_i * nodeY_i;
            }

            detJ = J[0, 0] * J[1, 1] - J[0, 1] * J[1, 0];

            double invDetJ = 1.0 / detJ;

            J1[0, 0] = invDetJ * J[1, 1];
            J1[0, 1] = -invDetJ * J[0, 1];
            J1[1, 0] = -invDetJ * J[1, 0];
            J1[1, 1] = invDetJ * J[0, 0];

            if (calculateGlobalDerivatives == true)
            {
                for (int i = 0; i < 4; i++)
                {
                    double dn_dxi_i = UniversalElement.dn_dxi[pcIndex, i];
                    double dn_deta_i = UniversalElement.dn_deta[pcIndex, i];

                    dn_dx[i] = J1[0, 0] * dn_dxi_i + J1[0, 1] * dn_deta_i;
                    dn_dy[i] = J1[1, 0] * dn_dxi_i + J1[1, 1] * dn_deta_i;
                }
            }
        }


        public override string ToString()
        {
            string jMatrix = $"\n\nJ=\n[{J[0, 0]:F5}, {J[0, 1]:F5}]\n [{J[1, 0]:F5}, {J[1, 1]:F5}]";
            string jInvMatrix = $"\n\nJ_Inv=\n[{J1[0, 0]:F5}, {J1[0, 1]:F5}]\n [{J1[1, 0]:F5}, {J1[1, 1]:F5}]";

            return $"\nDetJ={detJ:F9}, {jMatrix}, {jInvMatrix}";
        }

    }
}
