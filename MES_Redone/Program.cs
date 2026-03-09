namespace MES_Redone
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Grid grid = new Grid();
            grid.LoadFromFile("Test1_4_4.txt");
            grid.PrintSummary();
            int N = grid.GlobalData.NodesNumber;
            grid.GlobalH = new double[N, N];

            UniversalElement UniversalElement = new UniversalElement(GlobalData.n_1D_points);

            Console.WriteLine("\n\nJest " + grid.GlobalData.ElementsNumber + " elementow i " + grid.GlobalData.NodesNumber + " wezlow");

            grid.CalculateAllJacobians(UniversalElement);
            grid.CalculateLocalMatricesAndVectors(UniversalElement);

            grid.AssembleGlobalConductivityMatrix();
            grid.AssembleGlobalConductivityMatrixbc();
            grid.AggregateAllP();
            grid.AggregateAllC();


            //grid.PrintGlobalHbc();
            //grid.PrintGlobalH();
            //grid.PrintGlobalP();
            //grid.PrintGlobalC();

            int n = grid.GlobalData.NodesNumber;
            double dT = grid.GlobalData.SimulationStepTime;
            double totalTime = grid.GlobalData.SimulationTime;

            
            double[] t0 = new double[n];
            for (int i = 0; i < n; i++) t0[i] = grid.GlobalData.InitialTemp;

            //[A] = [H] + [C]/dT
            double[,] A = new double[n, n];
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    A[i, j] = grid.GlobalH[i, j] + (grid.GlobalC[i, j] / dT);
                }
            }

            Console.WriteLine("\n=== ROZPOCZĘCIE SYMULACJI CZASOWEJ ===");

            //petla czasu
            for (double time = dT; time <= totalTime; time += dT)
            {
                //przygotowanie wektora efektywnego: B = ([C]/dT)*t0 - {P}
                double[] B = new double[n];
                for (int i = 0; i < n; i++)
                {
                    double sumC_t0 = 0;
                    for (int j = 0; j < n; j++)
                    {
                        sumC_t0 += (grid.GlobalC[i, j] / dT) * t0[j];
                    }
                    B[i] = sumC_t0 + grid.GlobalP[i];
                }

                //ROZWIĄZANIE UKŁADU RÓWNAŃ
                double[] t1 = GaussSolver.Solve(A, B);

                //WYŚWIETLENIE WYNIKÓW (Min i Max temp)
                Console.WriteLine($"Czas: {time,5}s | Min: {t1.Min(),8:F10} | Max: {t1.Max(),8:F10}");

                //NADPISANIE t0 DLA KOLEJNEGO KROKU
                t0 = t1;
            }

            Console.WriteLine("\nSymulacja zakończona.");
            Console.ReadKey();

            Console.ReadKey();
        }
    }
}