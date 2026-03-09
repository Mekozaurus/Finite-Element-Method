# 2D Heat Transfer Solver - Finite Element Method

## Project Overview
This project is a technical implementation of the Finite Element Method (FEM) designed to simulate non-stationary (transient) heat conduction in two-dimensional structures. The solver accounts for internal thermal conduction and convective boundary conditions on the edges of the analyzed domain.

## Key Features
* Transient Analysis: Implementation of the Implicit Euler Scheme to ensure numerical stability for various time step sizes.
* Universal Element Technology: Utilizes a 4-node quadrilateral reference element with dynamic Gaussian Quadrature integration, supporting 1 to 4 points per dimension.
* Automated Global Assembly: Logic for aggregating local matrices into global Stiffness (H), Capacity (C), and Load (P) systems.
* Numerical Linear Algebra: Custom Gaussian Elimination solver with partial pivoting for solving the resulting systems of linear equations.
* Geometric Mapping: Jacobian matrix calculations for transforming coordinates from the local normalized space to the global physical space.

## Mathematical Model
The solver addresses the matrix form of the thermal energy balance equation:
$$([H] + \frac{[C]}{\Delta\tau}) \{t_{1}\} = \frac{[C]}{\Delta\tau} \{t_{0}\} + \{P\}$$

Where:
* [H] - Global Stiffness Matrix, representing conduction and convection.
* [C] - Global Heat Capacity Matrix, representing thermal inertia.
* {P} - Global Heat Load Vector, representing external thermal fluxes.
* {t1}, {t0} - Temperature vectors at the current and previous time steps respectively.
* Δτ - Simulation time step increment.

## Project Structure
* Grid.cs: Main orchestrator for mesh data handling and the global assembly process.
* ElemUniv.cs: Definition of the reference element, containing precalculated shape functions.
* Gauss.cs: Utility class providing nodes and weights for Gaussian integration.
* GaussSolver.cs: Mathematical engine for solving linear equation systems.
* GlobalData.cs: Parser for simulation parameters and material properties.

## Usage and Input Format
The program processes simulation data from a specifically formatted text file. Below is an example configuration for a 4x4 grid based on the provided test data:

```text
SimulationTime 500
SimulationStepTime 50
Conductivity 25
Alfa 300
Tot 1200
InitialTemp 100
Density 7800
SpecificHeat 700
Nodes number 16
Elements number 9
*Node
      1,  0.100000001, 0.00499999989
      2, 0.0666666701, 0.00499999989
      ...
*Element, type=DC2D4
 1,  1,  2,  6,  5
 2,  2,  3,  7,  6
 ...
*BC
1, 2, 3, 4, 5, 8, 9, 12, 13, 14, 15, 16
```
To execute a simulation:

- Load the target .txt file in the Program.cs main method.
  There are example .txt files in the /bin/Debug/net7.0 to choose from. The name of a chosen file needs to be inserted in the ```grid.LoadFromFile("Test1_4_4.txt");``` line in Program.cs main method.

- Compile and run the application using the .NET environment.

- Monitor the console output for minimum and maximum temperatures calculated for each time increment.

Developed for computational mechanics and numerical methods research.
