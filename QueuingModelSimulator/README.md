# Queuing Model & Simulator

Six queuing models on the **Calculator** tab, plus a multi-counter **Simulation** tab.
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
- Services/QueueSimulator.cs   the simulator (used by all six models)
- Controllers/                 HomeController, QueueController
- Views/                       Calculator and Simulation pages, shared layout

URLs: `/` (home), `/Queue/Calculator`, `/Queue/Simulation`

## Inputs and formulas
All times are in minutes. Distributions: exponential, gamma, normal, uniform (parameters, mean + variance, or mean + CV²).
M/M/1, M/M/c: exact. M/G/1: Pollaczek-Khinchine. G/G/1: Marchal. M/G/c, G/G/c: Wq(M/M/c) x (Ca² + Cs²)/2.
With CSV data, general distributions take their variance from the data.

## Simulator
Line per counter (join shortest), customers from the class cumulative Poisson table.
