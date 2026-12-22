# Queuing Model & Simulator

Six queuing models in the **Calculator**, and a matching **Simulator** for each.
M/M/1, M/M/c, M/G/1, G/G/1, M/G/c, G/G/c.
CSV data: `Data/zellbury_queue_observations.csv`.

## How to run
1. Install the .NET 11 SDK (check with `dotnet --version`).
2. In this folder run:  `dotnet run`
3. Open the link it prints (example: http://localhost:5000).
   Internet is needed (Bootstrap and Chart.js load from CDN).
Or open `QueuingModelSimulator.csproj` in Visual Studio and press F5.

## Folder map
- Models/                      data classes (inputs, results, model info)
- Services/DataService.cs      reads the CSV, calculates lambda and mu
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
In the simulator with CSV data, lambda, mu and variances come from the file.

## Simulator
Pick one of the six models. M/M/1, M/G/1, G/G/1 use 1 counter; the "c" models use the number you enter.
- **Priority:** without, non-preemptive, or preemptive (interrupted service resumes later). Priorities 1 (highest) to N are given randomly; the CSV has none. Both runs use the same customers.
- **Waiting line:** one shared line (matches the formulas) or one line per counter (join shortest).
- **Random:** M arrivals use the class cumulative Poisson table (whole-minute gaps); G arrivals use the chosen distribution.
- **CSV:** replays the recorded arrival and service times, so the model choice only sets the number of counters and the formula it is compared with.
