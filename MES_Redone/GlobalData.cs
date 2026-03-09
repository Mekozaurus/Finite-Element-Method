using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MES_Redone
{
    public class GlobalData
    {
        /// <summary>
        /// Całkowity czas trwania symulacji (w sekundach).
        /// </summary>
        public double SimulationTime { get; set; }

        /// <summary>
        /// Krok czasowy symulacji dla rozwiązywania problemów nieustalonych.
        /// </summary>
        public double SimulationStepTime { get; set; }

        /// <summary>
        /// Przewodność cieplna materiału ($W/(m \cdot K)$).
        /// </summary>
        public double Conductivity { get; set; }

        /// <summary>
        /// Współczynnik konwekcyjnej wymiany ciepła ($\alpha$).
        /// </summary>
        public double Alfa { get; set; }

        /// <summary>
        /// Temperatura otoczenia (zewnętrzna).
        /// </summary>
        public double Tot { get; set; }

        /// <summary>
        /// Początkowa temperatura we wszystkich węzłach.
        /// </summary>
        public double InitialTemp { get; set; }

        /// <summary>
        /// Gęstość materiału ($\rho$).
        /// </summary>
        public double Density { get; set; }

        /// <summary>
        /// Ciepło właściwe ($c$).
        /// </summary>
        public double SpecificHeat { get; set; }

        /// <summary>
        /// Liczba węzłów w siatce (odczytywana z pliku wejściowego).
        /// </summary>
        public int NodesNumber { get; set; }

        /// <summary>
        /// Liczba elementów w siatce (odczytywana z pliku wejściowego).
        /// </summary>
        public int ElementsNumber { get; set; }

        /// <summary>
        /// Liczba 1D punktów całkowania Gaussa (np. 2 dla 2x2). 
        /// Wartość statyczna.
        /// </summary>
        public static int n_1D_points = 2;

        /// <summary>
        /// Całkowita liczba punktów całkowania 
        /// Wartość statyczna.
        /// </summary>
        public static int npc = n_1D_points * n_1D_points;

        /// <summary>
        /// Zwraca formatowany ciąg znaków zawierający wszystkie dane globalne.
        /// </summary>
        /// <returns>Ciąg znaków z podsumowaniem danych globalnych.</returns>
        public override string ToString()
        {
            return $"SimulationTime={SimulationTime}, StepTime={SimulationStepTime}, " +
                   $"Conductivity={Conductivity}, Alfa={Alfa}, Tot={Tot}, " +
                   $"InitialTemp={InitialTemp}, Density={Density}, SpecificHeat={SpecificHeat}, " +
                   $"Nodes={NodesNumber}, Elements={ElementsNumber}";
        }
    }
}
