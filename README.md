# Gym Ranker | RankMyLift

[RankMyLift](https://rankmylift.com/) is a free, noncommercial fitness benchmarking application and personal software engineering project. It compares users' individual lifts or strength scores against observed powerlifting competition results and visualizes their position in the corresponding empirical distribution.

## Current features

- Bench press, squat and deadlift percentile comparisons by age, sex, weight class, drug-tested status and equipment category.
- Global DOTS and Wilks percentile comparisons within age and sex cohorts.
- Kilogram and pound inputs, sample counts, ECDF charts and feedback for insufficient data.
- No account requirement. The application provides a privacy notice and a `/health` endpoint.

## Architecture

```mermaid
flowchart TD
    A[OpenPowerlifting CSV] --> B[Gym Calculator offline generator]
    B --> C[Precomputed percentile JSON]
    C --> D[PrecomputedStats singleton cache]
    D --> E[LiftAnalysisService]
    E --> F[LiftStatsController]
    F --> G[Razor views and Chart.js]
```

| Project | Role |
| --- | --- |
| `GymRanker.Presentation` | ASP.NET Core MVC, Razor, JavaScript and CSS (.NET 10). |
| `GymRanker.BLL` | Precomputed data loading, caching, percentile queries and cohort helpers (.NET 10). |
| `GymRanker.Domain` | Legacy lift-stat entity and repository abstraction (.NET 9). |
| `GymRanker.DAL` | Legacy EF Core persistence and migrations (.NET 9). |

The active calculator depends on the BLL and precomputed files. `Program.cs` does not register the legacy database repository. The companion [Gym Calculator](https://github.com/danielsar123/gym-calculator) repository generates the artifacts offline, supporting efficient binary-search queries without a request-time database or raw CSV scan.

## Running locally

Install a .NET SDK supporting the solution's target frameworks and run from the repository root.

```powershell
dotnet restore GymRanker.sln
dotnet build GymRanker.sln
dotnet run --project GymRanker.Presentation/GymRanker.Presentation.csproj
```

For working percentile calculations, generate the JSON files using Gym Calculator and place them under `GymRanker.Presentation/Data/Percentiles` or configure an existing directory:

```powershell
$env:Precomputed__BaseDir = 'C:\data\percentiles'
dotnet run --project GymRanker.Presentation/GymRanker.Presentation.csproj
```

The default file pattern is `precomputed_{ageClass}.json`, with age keys normalized to underscores. Include the generator's `dataset-manifest.json` alongside those files. The application verifies declared artifact hashes before caching each age file and displays the source export date and revision in the data attribution panel. Local and published data artifacts must be supplied separately from the Git checkout.

## Methodology

The public [calculation methodology](https://rankmylift.com/methodology) explains record cleaning, comparison groups, percentile calculations, sample-size requirements and data provenance.

RankMyLift uses inclusive empirical cumulative distributions. A displayed 75th percentile means 75% of eligible observations had a value less than or equal to the input. The sample consists of competition records and can include repeat appearances by the same athlete. For individual lifts comparison groups are filtered by age, sex, weight class, tested status and equipment. Global score curves group by age and sex and require eligible complete lifts. The public result requires at least 30 metric observations and a populated curve.

Read [architecture and operations](docs/ARCHITECTURE.md) for the request flow, data contract and verification steps, the [calculation methodology](docs/METHODOLOGY.md) for the comparison populations and statistical definitions, and the [roadmap](docs/ROADMAP.md) for planned development. The producer's [data contract](https://github.com/danielsar123/gym-calculator/blob/main/docs/DATA-CONTRACT.md) documents cohort and serialization semantics.

## Attribution

Powerlifting data originates from the [OpenPowerlifting project](https://www.openpowerlifting.org/). See the [official dataset page](https://www.openpowerlifting.org/data) for releases and data attribution requirements.
