using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MES_Redone
{
    public class Element
    {
        public int ID { get; set; }
        public List<int> NodeIDs { get; set; }

        public double[] Jacobians = new double[GlobalData.npc];

        public double[,] LocalH { get; set; } = new double[4, 4];
        public double[,] LocalHbc { get; set; } = new double[4, 4];
        public double[,] LocalC { get; set; } = new double[4, 4];
        public double[] LocalP { get; set; } = new double[4];


        public Element(int id, List<int> nodeIDs)
        {
            ID = id;
            NodeIDs = nodeIDs;
        }



        public override string ToString()
        {
            return $"Element {ID}: {string.Join(", ", NodeIDs)}";
        }
    }
}
