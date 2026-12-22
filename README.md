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
- Controllers/CalculatorPage.cs    Calculator page: receives the form, shows the answers
- Controllers/CalculatorInput.cs   Calculator: rate and variance from the typed values
- Controllers/Formulas.cs          formulas of the six models (used by both pages)
- Controllers/SimulationPage.cs    Simulator page: receives the form, runs the steps in order
- Controllers/SimulationInput.cs   Simulator: average time and variance from the typed values
- Controllers/CreateCustomers.cs   step 1: arrival and service times of the customers
- Controllers/RandomTimes.cs       one random time from the chosen distribution
- Controllers/ServeCustomers.cs    step 2: the event loop, with and without priority
- Controllers/RunResults.cs        totals and averages of one run
- Controllers/HomeController.cs   home page
- Views/                          Calculator and Simulation pages, shared layout

The code uses no model classes, services, interfaces or inheritance: only variables, arrays, if/else, loops and formulas.
ASP.NET still requires the two controller classes. QueueController is split over the files above using `partial`.

URLs: `/` (home), `/Queue/Calculator`, `/Queue/Simulation`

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
