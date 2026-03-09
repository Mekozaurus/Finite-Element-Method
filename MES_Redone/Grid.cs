using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace MES_Redone
{
    public class Grid
    {
        public GlobalData GlobalData { get; set; } = new GlobalData();

        /// <summary>
        /// Lista wszystkich węzłów (obiektów Node) w siatce.
        /// </summary>
        public List<Node> Nodes { get; set; } = new List<Node>();

        /// <summary>
        /// Lista wszystkich elementów (obiektów Element) w siatce.
        /// </summary>
        public List<Element> Elements { get; set; } = new List<Element>();

        public double[,] GlobalH;
        public double[,] GlobalHbc;
        public double[] GlobalP;
        public double[,] GlobalC;

        public void LoadFromFile(string path)
        {
            if (!File.Exists(path))
                throw new FileNotFoundException($"Nie znaleziono pliku: {path}");

            string[] lines = File.ReadAllLines(path);
            var culture = CultureInfo.InvariantCulture;

            int i = 0;
            while (i < lines.Length)
            {
                string line = lines[i].Trim();

                if (string.IsNullOrWhiteSpace(line))
                {
                    i++;
                    continue;
                }

                // wczytywanie
                if (line.StartsWith("SimulationTime")) GlobalData.SimulationTime = double.Parse(line.Split()[1], culture);
                else if (line.StartsWith("SimulationStepTime")) GlobalData.SimulationStepTime = double.Parse(line.Split()[1], culture);
                else if (line.StartsWith("Conductivity")) GlobalData.Conductivity = double.Parse(line.Split()[1], culture);
                else if (line.StartsWith("Alfa")) GlobalData.Alfa = double.Parse(line.Split()[1], culture);
                else if (line.StartsWith("Tot")) GlobalData.Tot = double.Parse(line.Split()[1], culture);
                else if (line.StartsWith("InitialTemp")) GlobalData.InitialTemp = double.Parse(line.Split()[1], culture);
                else if (line.StartsWith("Density")) GlobalData.Density = double.Parse(line.Split()[1], culture);
                else if (line.StartsWith("SpecificHeat")) GlobalData.SpecificHeat = double.Parse(line.Split()[1], culture);
                else if (line.StartsWith("Nodes number")) GlobalData.NodesNumber = int.Parse(line.Split()[2]);
                else if (line.StartsWith("Elements number")) GlobalData.ElementsNumber = int.Parse(line.Split()[2]);

                // wezly
                else if (line.StartsWith("*Node"))
                {
                    i++;
                    while (i < lines.Length && !lines[i].StartsWith("*Element"))
                    {
                        string nodeLine = lines[i].Trim();
                        if (string.IsNullOrWhiteSpace(nodeLine)) { i++; continue; }

                        string[] parts = nodeLine.Split(',');
                        int id = int.Parse(parts[0]);
                        double x = double.Parse(parts[1], culture);
                        double y = double.Parse(parts[2], culture);
                        Nodes.Add(new Node(id, x, y));
                        i++;
                    }
                    continue;
                }

                // elementy
                else if (line.StartsWith("*Element"))
                {
                    i++;
                    while (i < lines.Length && !lines[i].StartsWith("*BC"))
                    {
                        string elemLine = lines[i].Trim();
                        if (string.IsNullOrWhiteSpace(elemLine)) { i++; continue; }

                        string[] parts = elemLine.Split(',');
                        int id = int.Parse(parts[0]);
                        List<int> nodeIDs = new List<int>();

                        for (int j = 1; j < parts.Length; j++)
                        {
                            nodeIDs.Add(int.Parse(parts[j]));
                        }

                        Elements.Add(new Element(id, nodeIDs));
                        i++;
                    }
                    continue;
                }

                // warunki brzegowe
                else if (line.StartsWith("*BC"))
                {
                    i++;
                    if (i < lines.Length)
                    {
                        string bcLine = lines[i].Trim();
                        string[] parts = bcLine.Split(',');
                        foreach (string p in parts)
                        {
                            int id = int.Parse(p);
                            Node node = Nodes.Find(n => n.ID == id);
                            if (node != null) node.BoundaryCondition = true;
                        }
                    }
                }

                i++;
            }
        }

        public void PrintSummary()
        {
            Console.WriteLine("=== GLOBAL DATA ===");
            Console.WriteLine(GlobalData);

            Console.WriteLine("\n=== NODES ===");
            foreach (var node in Nodes)
                Console.WriteLine(node);

            Console.WriteLine("\n=== ELEMENTS ===");
            foreach (var elem in Elements)
                Console.WriteLine(elem);
        }

        public void CalculateAllJacobians(UniversalElement UniversalElement)
        {
            foreach (var element in Elements)
            {
                CalculateElementJacobians(this, element, UniversalElement);
            }
        }

        //ponizsze glownie do wyswietlania
        public void CalculateElementJacobians(Grid grid, Element element, UniversalElement UniversalElement)
        {
            List<Node> elementNodes = new List<Node>();

            foreach (int id in element.NodeIDs)
            {
                Node foundNode = grid.Nodes.Find(n => n.ID == id);
                if (foundNode != null)
                {
                    elementNodes.Add(foundNode);
                }
            }

            //Console.WriteLine($"\n--- Element {element.ID} (Węzły: {string.Join(", ", element.NodeIDs)}) ---");

            for (int pc = 0; pc < GlobalData.npc; pc++)
            {
                Jacobian jacobian = new Jacobian(UniversalElement, pc, elementNodes);
                element.Jacobians[pc] = jacobian.detJ;

                //Console.WriteLine($"\n--- PUNKT CAŁKOWANIA {pc + 1} (xi={UniversalElement.xi_nodes[pc]:F4}, eta={UniversalElement.eta_nodes[pc]:F4}) ---");
                //Console.WriteLine("Pochodne dN/dxi (w kolejności N1, N2, N3, N4):");
                //Console.Write("  ");
                for (int i = 0; i < 4; i++)
                {
                    //Console.Write($"dN{i + 1}/dxi = {UniversalElement.dn_dxi[pc, i]:F6} | \n");
                }
                //Console.WriteLine();

                //Console.WriteLine("Pochodne dN/deta (w kolejności N1, N2, N3, N4):");
                //Console.Write("  ");
                for (int i = 0; i < 4; i++)
                {
                    //Console.Write($"dN{i + 1}/deta = {UniversalElement.dn_deta[pc, i]:F6} | \n");
                }
                //Console.WriteLine();

                //Console.WriteLine("\nDane Jakobiana:");
                //Console.WriteLine(jacobian.ToString());
                //Console.WriteLine(new string('=', 40));

            }

        }

        //---------------------------H---------------------

        public void CalculateLocalMatricesAndVectors(UniversalElement UniversalElement)
        {
            Console.WriteLine("\n=== 2. OBLICZANIE LOKALNYCH MACIERZY H ===");
            foreach (var element in Elements)
            {
                ComputeElementConductivityMatrix(this, element, UniversalElement);
                ComputeElementConductivityMatrixbc(element, UniversalElement);
                ComputeElementLoadVector(element, UniversalElement);
                CalculateElementC(element, UniversalElement);
                //Console.WriteLine($"Element {element.ID} - Macierz H (Volume) obliczona.");

                PrintLocalH(element);
            }
        }

        public void PrintLocalH(Element element)
        {
            Console.WriteLine($"\n[H] Lokalna dla Elementu {element.ID} (Węzły: {string.Join(", ", element.NodeIDs)}):");

            // Wyświetlanie Macierzy LocalH (4x4)
            for (int i = 0; i < 4; i++)
            {
                Console.Write("[");
                for (int j = 0; j < 4; j++)
                {
                    // Używamy formatowania F4 dla czytelności
                    Console.Write($"{element.LocalH[i, j],12:F4}");
                }
                Console.WriteLine(" ]");
            }

        }

        public void ComputeElementConductivityMatrix(Grid grid, Element element, UniversalElement UniversalElement)
        {
            List<Node> elementNodes = new List<Node>();
            for (int i = 0; i < 4; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    element.LocalH[i, j] = 0;
                }
            }

            foreach (int id in element.NodeIDs)
            {
                Node foundNode = grid.Nodes.Find(n => n.ID == id);
                if (foundNode != null)
                {
                    elementNodes.Add(foundNode);
                }
            }

            for (int pc = 0; pc < GlobalData.npc; pc++)
            {
                Jacobian jacobian = new Jacobian(UniversalElement, pc, elementNodes, true);
                double k = grid.GlobalData.Conductivity;
                double w = UniversalElement.weights[pc];
                double detJ = jacobian.detJ;

                //wypelniamy LocalH
                for (int i = 0; i < 4; i++)
                {
                    for (int j = 0; j < 4; j++)
                    {
                        element.LocalH[i, j] += k * (jacobian.dn_dx[i] * jacobian.dn_dx[j] + jacobian.dn_dy[i] * jacobian.dn_dy[j]) * w * detJ;
                    }
                }
            }
        }

        public void AssembleGlobalConductivityMatrix()
        {
            GlobalH = new double[GlobalData.NodesNumber, GlobalData.NodesNumber];

            foreach (var element in Elements)
            {
                for (int i = 0; i < 4; i++)
                {
                    for (int j = 0; j < 4; j++)
                    {
                        int id_global_row = element.NodeIDs[i] - 1;
                        int id_global_col = element.NodeIDs[j] - 1;

                        GlobalH[id_global_row, id_global_col] += element.LocalH[i, j];
                    }
                }
            }
        }

        public void PrintGlobalH()
        {
            Console.WriteLine("\n=== MACIERZ GLOBALNA H ===");
            for (int i = 0; i < GlobalData.NodesNumber; i++)
            {
                for (int j = 0; j < GlobalData.NodesNumber; j++)
                {
                    if (GlobalH[i, j] == 0)
                    {
                        Console.Write($"{0,10} "); // Puste miejsce lub 0
                    }
                    else
                    {
                        Console.Write($"{GlobalH[i, j],10:F4} ");
                    }
                }
                Console.WriteLine();
            }
        }

        //---------------------------H---------------------

        /// <summary>
        /// Oblicza Macierz Konwekcji [Hbc] dla wszystkich krawędzi elementu z BC
        /// i dodaje Hbc do LocalH elementu. POMINIĘTO WEKTOR OBCAŻEŃ {P}.
        /// </summary>
        public void ComputeElementConductivityMatrixbc(Element element, UniversalElement UniversalElement)
        {
            // zeruje Hbc
            for (int i = 0; i < 4; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    element.LocalHbc[i, j] = 0.0;
                }
            }

            bool[] bcEdges = CheckBoundaryConditions(element);
            List<Node> elementNodes = GetElementNodes(element);


            //po wszystkich krawędziach
            for (int edge = 0; edge < 4; edge++)
            {
                if (bcEdges[edge] == true)
                {
                    int nodeIdx2 = (edge == 3) ? 0 : edge + 1;

                    Node node1 = elementNodes[edge];
                    Node node2 = elementNodes[nodeIdx2];

                    // L wyliczane z pitagorasa
                    double L = Math.Sqrt(Math.Pow(node2.X - node1.X, 2) + Math.Pow(node2.Y - node1.Y, 2));

                    //Jakobian w 1d to L/2
                    double detJs = L / 2.0;

                    UniversalElement.Surface surfaceData = UniversalElement.SurfaceList[edge];

                    for (int pc = 0; pc < GlobalData.n_1D_points; pc++)
                    {
                        double weight = surfaceData.Weights1d[pc];
                        double factor = GlobalData.Alfa * weight * detJs;

                        for (int i = 0; i < 4; i++)
                        {
                            for (int j = 0; j < 4; j++)
                            {
                                double Ni = surfaceData.N_values[pc, i];
                                double Nj = surfaceData.N_values[pc, j];

                                // [Hbc]rc += Alfa * N_r * N_c * w * detJs
                                element.LocalHbc[i, j] += factor * Ni * Nj;
                            }
                        }
                    }

                }
            }

            //dodanie Hbc do LocalH (sumowanie udziału konwekcyjnego z objętościowym)
            for (int r = 0; r < 4; r++)
                for (int c = 0; c < 4; c++)
                    element.LocalH[r, c] += element.LocalHbc[r, c];

        }

        public void AssembleGlobalConductivityMatrixbc()
        {
            GlobalHbc = new double[GlobalData.NodesNumber, GlobalData.NodesNumber];

            foreach (var element in Elements)
            {
                // Przeglądanie lokalnej macierzy element.LocalHbc (4x4)
                for (int i = 0; i < 4; i++) // Wiersz w macierzy lokalnej
                {

                    int globalIdRow = element.NodeIDs[i] - 1;

                    for (int j = 0; j < 4; j++)
                    {
                        int globalIdCol = element.NodeIDs[j] - 1;

                        GlobalHbc[globalIdRow, globalIdCol] += element.LocalHbc[i, j];
                    }
                }
                //Console.WriteLine($"Element {element.ID} - Macierz Hbc zagregowana.");
            }
        }

        public void PrintGlobalHbc()
        {
            Console.WriteLine("\n=== MACIERZ GLOBALNA HBC ===");
            for (int i = 0; i < GlobalData.NodesNumber; i++)
            {
                for (int j = 0; j < GlobalData.NodesNumber; j++)
                {
                    if (Math.Abs(GlobalHbc[i, j]) < 1e-10)
                    {
                        Console.Write($"{"0",10} ");
                    }
                    else
                    {
                        Console.Write($"{GlobalHbc[i, j],10:F4} ");
                    }
                }
                Console.WriteLine();
            }
        }
        public bool[] CheckBoundaryConditions(Element element)
        {
            //krawędzie typu [1-2, 2-3, itd.]
            List<Node> elementNodes = GetElementNodes(element);

            bool[] bcEdges = new bool[4];

            // Sprawdzanie Krawędzi 1 (węzły 0 i 1)
            bcEdges[0] = elementNodes[0].BoundaryCondition && elementNodes[1].BoundaryCondition;

            // Sprawdzanie Krawędzi 2 (węzły 1 i 2)
            bcEdges[1] = elementNodes[1].BoundaryCondition && elementNodes[2].BoundaryCondition;

            // Sprawdzanie Krawędzi 3 (węzły 2 i 3)
            bcEdges[2] = elementNodes[2].BoundaryCondition && elementNodes[3].BoundaryCondition;

            // Sprawdzanie Krawędzi 4 (węzły 3 i 0)
            bcEdges[3] = elementNodes[3].BoundaryCondition && elementNodes[0].BoundaryCondition;

            return bcEdges;
        }

        public void ComputeElementLoadVector(Element element, UniversalElement UniversalElement)
        {
            for (int i = 0; i < 4; i++) element.LocalP[i] = 0.0;
            bool[] bcEdges = CheckBoundaryConditions(element);
            List<Node> elementNodes = GetElementNodes(element);

            for (int edge = 0; edge < 4; edge++)
            {
                if (bcEdges[edge] == true)
                {
                    int nodeIdx2;
                    if (edge == 3)
                    {
                        nodeIdx2 = 0;
                    }
                    else
                    {
                        nodeIdx2 = edge + 1;
                    }

                    Node n1 = elementNodes[edge];
                    Node n2 = elementNodes[nodeIdx2];

                    double L = Math.Sqrt(Math.Pow(n2.X - n1.X, 2) + Math.Pow(n2.Y - n1.Y, 2));
                    double detJs = L / 2.0;

                    var surfaceData = UniversalElement.SurfaceList[edge];

                    for (int pc = 0; pc < GlobalData.n_1D_points; pc++)
                    {
                        double w = surfaceData.Weights1d[pc]; // waga

                        // Stały czynnik przed wektorem funkcji kształtu: alfa * Tot * waga * detJ
                        double factor = GlobalData.Alfa * GlobalData.Tot * w * detJs;

                        for (int i = 0; i < 4; i++)
                        {
                            //P_i = suma(alfa * N_i * Tot * w * detJ)
                            element.LocalP[i] += factor * surfaceData.N_values[pc, i];
                        }
                    }
                }


            }
        }

        public void AggregateAllP()
        {
            GlobalP = new double[GlobalData.NodesNumber];

            foreach (var element in Elements)
            {
                for (int i = 0; i < 4; i++)
                {
                    int globalIdx = element.NodeIDs[i] - 1;

                    GlobalP[globalIdx] += element.LocalP[i];
                }
            }
        }

        public void PrintGlobalP()
        {
            Console.WriteLine("\n=== WEKTOR GLOBALNY {P} ===");
            for (int i = 0; i < GlobalP.Length; i++)
            {
                Console.WriteLine($"Węzeł {i + 1,2}: {GlobalP[i],12:F4}");
            }
        }

        public void CalculateElementC(Element element, UniversalElement UniversalElement)
        {
            List<Node> elementNodes = GetElementNodes(element);

            for (int pc = 0; pc < GlobalData.npc; pc++)
            {
                Jacobian jacobian = new Jacobian(UniversalElement, pc, elementNodes);
                double detJ = Math.Abs(jacobian.detJ);
                double w = UniversalElement.weights[pc];
                double specificHeat = GlobalData.SpecificHeat;
                double density = GlobalData.Density;

                for (int i = 0; i < 4; i++)
                {
                    for (int j = 0; j < 4; j++)
                    {
                        //C = calka( gestosc * cw * N * N^T * detJ )
                        element.LocalC[i, j] += density * specificHeat * UniversalElement.N[pc, i] * UniversalElement.N[pc, j] * detJ * w;
                    }
                }
            }
        }

        public void PrintLocalC(Element element)
        {
            Console.WriteLine($"\n[C] Lokalna dla Elementu {element.ID} (Węzły: {string.Join(", ", element.NodeIDs)}):");

            // Wyświetlanie Macierzy LocalC (4x4)
            for (int i = 0; i < 4; i++)
            {
                Console.Write("[");
                for (int j = 0; j < 4; j++)
                {
                    // Używamy formatowania ,12:F4 dla zachowania równych kolumn
                    Console.Write($"{element.LocalC[i, j],12:F4}");
                }
                Console.WriteLine(" ]");
            }
        }
        public void AggregateAllC()
        {
            int n = GlobalData.NodesNumber;
            GlobalC = new double[n, n];

            foreach (var element in Elements)
            {
                for (int i = 0; i < 4; i++)
                {
                    for (int j = 0; j < 4; j++)
                    {
                        int row = element.NodeIDs[i] - 1;
                        int col = element.NodeIDs[j] - 1;
                        GlobalC[row, col] += element.LocalC[i, j];
                    }
                }
            }
        }
        public void PrintGlobalC()
        {
            Console.WriteLine("\n=== MACIERZ GLOBALNA C ===");
            int N = GlobalData.NodesNumber;


            for (int i = 0; i < N; i++)
            {
                for (int j = 0; j < N; j++)
                {
                    if(Math.Abs(GlobalC[i, j]) < 1e-10)
                    {
                        Console.Write($"{"0",10} ");
                    }

                    else 
                    { 
                    Console.Write($"{GlobalC[i, j],10:F4} ");
                    }
                }
                Console.WriteLine();
            }
        }

        public List<Node> GetElementNodes(Element element)
        {
            List<Node> elementNodes = new List<Node>();
            foreach (int id in element.NodeIDs)
            {
                Node foundNode = Nodes.Find(n => n.ID == id);
                if (foundNode != null)
                {
                    elementNodes.Add(foundNode);
                }
            }
            return elementNodes;
        }
    }
}
