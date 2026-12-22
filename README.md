# Queuing Model & Simulator

Six queuing models in the **Calculator**, and a matching **Simulator** for each.
M/M/1, M/M/c, M/G/1, G/G/1, M/G/c, G/G/c.

## How to run
1. Install the .NET 11 SDK (check with `dotnet --version`).
2. In this folder run:  `dotnet run`
3. Open the link it prints (example: http://localhost:5000).
   Internet is needed (Bootstrap and Chart.js load from CDN).
Or open `QueuingModelSimulator.csproj` in Visual Studio and press F5.

## Folder map
- Models/                      data classes (inputs, results, model info)
- Services/DistributionHelper.cs  uniform and exponential random times
- Services/QueueModels/        one file per model's formulas
    - MM1Model.cs, MMSModel.cs, MG1Model.cs, GG1Model.cs, GGSModel.cs, MGSModel.cs
    - ErlangC.cs (helper maths for S servers), QueueModelBase.cs, IQueueModel.cs
- Services/QueueCatalog.cs     list of the six models and their rules
- Services/QueueSimulator.cs   the simulator (one engine for all six simulators)
- Controllers/                 HomeController, QueueController
- Views/                       Calculator and Simulation pages, shared layout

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
