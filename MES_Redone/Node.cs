using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MES_Redone
{
    public class Node
    {
        public int ID { get; set; }
        public double X { get; set; }
        public double Y { get; set; }
        public bool BoundaryCondition { get; set; }


        public Node(int id, double x, double y)
        {
            ID = id;
            X = x;
            Y = y;
        }

        public override string ToString()
        {
            string bc = BoundaryCondition ? " (BC)" : "";
            return $"{ID}: X={X:F9}, Y={Y:F9}{bc}";
        }
    }
}
