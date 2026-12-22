# Queuing Model & Simulator

Six queuing models in the **Calculator**, and a matching **Simulator** for each.
M/M/1, M/M/c, M/G/1, G/G/1, M/G/c, G/G/c.

## How to run
1. Install the .NET 11 SDK (check with `dotnet --version`).
2. In this folder run:  `dotnet run`
3. Open the link it prints (example: http://localhost:5000).
   Works offline (Bootstrap and Chart.js are in wwwroot/lib).
Or open `QueuingModelSimulator.csproj` in Visual Studio and press F5.

## Folder map
- Controllers/Calculator/   one file per model (MM1Calculator.cs ... MGSCalculator.cs),
  plus CalculatorPage.cs (form) and CalculatorInput.cs (rate and variance)
- Controllers/Simulator/    one file per model (MM1Simulator.cs ... MGSSimulator.cs),
  plus SimulationPage.cs (form), RunSimulation.cs (common steps), SimulationInput.cs,
  CreateCustomers.cs, RandomTimes.cs, ServeCustomers.cs, RunResults.cs
- Controllers/HomeController.cs   home page
- Views/                          Calculator and Simulation pages, shared layout

The code uses no model classes, services, interfaces or inheritance: only variables, arrays, if/else, loops and formulas.
ASP.NET still requires the two controller classes. QueueController is split over the files above using `partial`.

URLs: `/` (home), `/Queue/Calculator`, `/Queue/Simulation`

## Who explains what
| Member | Model files (Calculator + Simulator) |
|---|---|
| Noor | MM1, and how the project is put together |
| Omaima | MMS, MG1 |
| Aroosa | GG1 |
| Aliza | GGS |
| Hafsa | MGS |

## Inputs and formulas
All times are in minutes. Distributions: exponential, gamma, normal, uniform (parameters, mean + variance, or mean + CV²).
M/M/1, M/M/c: exact. M/G/1: Pollaczek-Khinchine. G/G/1: Marchal. M/G/c, G/G/c: Wq(M/M/c) x (Ca² + Cs²)/2.

## Simulator
Pick one of the six models. M/M/1, M/G/1, G/G/1 use 1 counter; the "c" models use the number you enter. All counters share one waiting line.
- **Priority:** without, non-preemptive, or preemptive. Priorities 1 (highest) to N are given randomly. Both runs use the same customers.
- **M arrivals:** gaps come from the cumulative Poisson table with mean = 1 / lambda, one customer per row until the cumulative probability reaches 1.
- **G arrivals:** chosen distribution, with the number of customers you enter (default 20).
- **Service times** are rounded to whole minutes.
- **Utilization** (counter table and chart) = counter's service time / total service time of all counters.
