# RankMyLift

RankMyLift is an account-free fitness benchmarking application built with .NET 10, MVC and Razor. Lifters can find their competition percentile and set a loadable target. Other tools compare hand strength with a U.S. survey, repetitions with published scores or research, and individual events with five military tests. Each result names its comparison group and explains what it measures.

[Live application](https://rankmylift.com/) · [Calculation methodology](https://rankmylift.com/methodology) · [Gym Calculator data pipeline](https://github.com/danielsar123/gym-calculator)

## Powerlifting snapshot

| Audited OpenPowerlifting snapshot | Scale |
| --- | ---: |
| Source competition records | 4,109,267 |
| Eligible competition records | 2,489,142 |
| Raw CSV | 838.30 MB |
| Serialized percentile snapshot, including manifest | 86.34 MB |
| Age-specific percentile artifacts | 15 |
| Cached percentile lookup | O(log U) |

Snapshot exported December 26, 2026, revision [`a3d94123`](https://gitlab.com/openpowerlifting/opl-data/-/commit/a3d94123). `U` is the number of distinct observed values in the selected metric distribution. The serialized snapshot is approximately 89.7% smaller than the source CSV by file size because it stores aggregated cumulative distributions and metadata.

### Features

- Bench press, squat and deadlift percentiles by age, sex, normalized bodyweight band, drug-tested category and equipment.
- Global Wilks and DOTS percentiles across bodyweight bands within age and sex groups.
- Kilogram and pound inputs, interactive ECDF charts and metric-specific sample counts.
- Target percentile calculator showing the weight needed for a chosen percentile and the difference from the submitted lift.
- [One-rep max calculator](docs/METHODOLOGY.md#one-rep-max-and-rep-chart) with a 1–10 rep chart and an optional estimate of reps at a second weight.
- Minimum sample-size handling, input validation and transparent comparison methodology.
- Dataset release attribution, checksum verification, responsive server-rendered pages and a public methodology endpoint.
- Combined grip strength with age and sex tables for U.S. adults aged 20+.
- Separate push-up and pull-up comparisons for Marine Corps PFT points and Norwegian recruit quartiles.
- Event-by-event gaps for five military tests, with alternatives and missing results shown separately.
- Plain-text training notes to copy on request. No account or server-side workout history.

## High-level system design

The system separates offline statistical processing from online request handling. **Gym Calculator** ingests the full OpenPowerlifting dataset, constructs comparison populations and materializes their empirical distributions. **Gym Ranker** consumes the resulting versioned artifacts as a read-only data layer, loads the required age partition into memory and answers percentile queries with binary search.

```mermaid
flowchart TB
    subgraph OFFLINE["Offline data pipeline · Gym Calculator"]
        direction LR
        CSV["OpenPowerlifting CSV"] --> GEN[".NET data generator"]
        GEN --> SNAP["Versioned JSON snapshot"]
        SNAP --> VALID["Schema and integrity validation"]
        REFS["NHANES files, military rules and published repetition tables"] --> GEN
        GEN --> SMALL["Four JSON references and three manifests"]
    end
    BROWSER["Browser · HTML and inline SVG"] <-->|HTTPS| EDGE["Cloudflare · CDN and security"]
    subgraph ONLINE["Online application · Azure App Service"]
        direction TB
        MVC["ASP.NET Core MVC and Razor"] --> BLL["Business logic and percentile engine"]
        BLL --> CACHE["In-process age-partition cache"]
        BLL --> RULES["Private reference files and per-dataset caches"]
        BLL --> FILES["Private JSON artifacts and manifest"]
    end
    EDGE <--> MVC
    SMALL -->|Reviewed files| RULES
    VALID -->|"Validated snapshot release"| FILES
    MVC -. Server telemetry .-> MONITOR["Azure Application Insights"]
```

| Repository | Responsibility |
| --- | --- |
| [Gym Calculator](https://github.com/danielsar123/gym-calculator) | Source ingestion, record eligibility, cohort normalization, ECDF construction, artifact generation and validation. |
| Gym Ranker | MVC request handling, query validation, artifact integrity checks, lazy caching, percentile lookup, visualization and public pages. |

The artifact boundary acts as the interface between data engineering and the application. A dataset refresh can be generated and validated independently of the web application, then transferred as a complete snapshot.

## Offline precomputation flow

```mermaid
flowchart TD
    INPUT["Versioned source CSV"] --> SHA["Hash source and stream records"]
    SHA --> FILTER{"Eligible competition record?"}
    FILTER -->|"No"| REJECT["Count exclusion reason"]
    FILTER -->|"Yes"| BUCKET["Normalize age, sex and measured bodyweight"]
    BUCKET --> LIFT["Individual lifts · age, sex, weight, tested, equipment"]
    BUCKET --> SCORE["Wilks and DOTS · age and sex"]
    LIFT --> ECDF["Filter positive metrics, group ties and compute cumulative percentages"]
    SCORE --> ECDF
    ECDF --> JSON["Serialize one percentile file per age group"]
    JSON --> MANIFEST["Write manifest with source metadata and artifact SHA-256"]
    REJECT --> MANIFEST
    MANIFEST --> TEST["Validate curves, counts, file hashes and deserialization budget"]
    TEST --> RELEASE["Release complete snapshot to Gym Ranker"]
```

Measured bodyweight and upper-inclusive weight bands align the generator's competition cohorts with the web application's user-input classification. Individual metrics have independent eligibility rules and sample counts. Global score distributions require three successful lifts and a positive published Wilks or DOTS value.

The [Gym Calculator pipeline documentation](https://github.com/danielsar123/gym-calculator) covers the generator's component design, data transformations and artifact validation in depth.

## Low-level system design

### Application components

| Component | Responsibility |
| --- | --- |
| `LiftStatsController` | Handles specific-lift and global-score requests, validates inputs, normalizes units and cohorts, and builds result view models. |
| `LiftAnalysisService` | Scoped business service that delegates statistical queries to the shared percentile engine. |
| `PrecomputedStats` | Singleton snapshot reader, concurrent in-memory cache, cohort resolution and ECDF lookup. |
| `LiftTargetCalculator` | Finds the minimum qualifying weight for each whole percentile in one pass over the selected lift distribution. |
| `LiftStandards` | Builds public weight-class tables and examples from the same curves and target calculations as the interactive form. |
| `AgeClassHelper` and `WeightClassHelper` | Convert age and measured bodyweight into the canonical artifact keys. |
| `PercentileSeriesResult` | Returns the percentile, observed values, cumulative percentages and metric sample count. |
| `PercentileResultViewModel` | Carries the result, comparison metadata, chart data and sufficient-data status to the Razor view. |
| `GripReference` and `MilitaryComparison` | Load and verify external JSON, then evaluate readings and event groups independently of the lifting snapshot. |
| `RepetitionBenchmarks` | Reads the two repetition files together, then scores one PFT event or compares counts with the study quartiles. |
| `MethodologyController` | Serves methodology and dataset provenance using the configured snapshot manifest. |

### Percentile request sequence

```mermaid
sequenceDiagram
    actor Browser
    participant Controller as LiftStatsController
    participant Service as LiftAnalysisService
    participant Stats as PrecomputedStats
    participant Cache as Age partition cache
    participant Disk as Private snapshot files
    Browser->>Controller: POST calculator form with antiforgery token
    Controller->>Controller: Validate DTO and normalize inputs
    alt Invalid input
        Controller-->>Browser: Form with validation feedback
    else Valid input
        Controller->>Service: ComputeLift or ComputeGlobal
        Service->>Stats: Query selected cohort and metric
        Stats->>Cache: GetOrAdd age partition
        alt Cache miss
            Stats->>Disk: Read age-specific JSON
            Disk-->>Stats: Serialized artifact bytes
            Stats->>Stats: Verify SHA-256 and deserialize
            Stats->>Cache: Add age partition
        else Cache hit
            Cache-->>Stats: Existing age partition
        end
        Stats->>Stats: Resolve metric and binary search values
        Stats-->>Service: PercentileSeriesResult
        Service-->>Controller: Percentile, sample count and curve
        Controller->>Controller: Check curve and minimum sample count
        Controller-->>Browser: Razor result or insufficient-data response
    end
```

The in-memory cache uses `ConcurrentDictionary<string, PrecomputedAgeClass>`. Each process warms age partitions as they are requested and retains the deserialized data for its lifetime. The manifest is loaded from the configured snapshot directory when the singleton is constructed. Its artifact hashes are checked during each initial age-file load.

### Storage model

The data layer contains one `PrecomputedAgeClass` JSON document per age group, with separate global and specific-lift trees.

```text
PrecomputedAgeClass
├── Global[sex]
│   ├── Count
│   ├── Dots → MetricCurve
│   └── Wilks → MetricCurve
└── Sex[sex].WeightClasses[weightClass]
    ├── Tested.Equipment[equipment] → EquipmentMetrics
    └── Untested.Equipment[equipment] → EquipmentMetrics

EquipmentMetrics = { Count, Bench, Squat, Deadlift }
MetricCurve = { Count, Values[], Pcts[] }
```

`Count` includes every valid observation in the corresponding metric, including ties. `Values` contains ascending, distinct observed values, and `Pcts` contains the corresponding inclusive cumulative percentages. The artifact file names and model types are shared through the [data contract](https://github.com/danielsar123/gym-calculator/blob/main/docs/DATA-CONTRACT.md).

### Query algorithm

For a submitted value `x` and `N` eligible observations, the inclusive ECDF percentile is

```text
percentile(x) = 100 × count(observations ≤ x) / N
```

For a sample of four bench presses `[100, 100, 150, 200]`, the artifact stores the following curve data.

```json
{
  "Count": 4,
  "Values": [100, 150, 200],
  "Pcts": [50, 75, 100]
}
```

A query of 125 kg uses the rightmost observed value less than or equal to 125. Its percentile is 50% because two of the four results are at or below it. Ties share one breakpoint, and a result below the observed minimum returns 0%.

The application resolves the cohort, uses `Array.BinarySearch` on the sorted values and returns the matching cumulative percentage. The result page requires at least 30 metric observations and supplies the chart with the selected distribution. The headline rounds the percentile to a whole number while the chart receives the unrounded percentage.

### Target percentile calculator

The calculator walks the sorted distribution once to find a target for each whole percentile from 1 to 100. It rounds each qualifying weight up to a multiple of 2.5 kg or 5 lb and looks up the rank at that weight. The result page uses these targets to update the weight, difference from the submitted lift and chart marker without another request.

For example, a 30-year-old male at 80 kg benching 100 kg in the Tested group with All equipment ranks at 6.65% across 21,222 competition results in the audited release. A 75th-percentile goal gives 162.5 kg. Entering equivalent pound measurements gives the same rank and a target of 360 lb after rounding to the next five pounds.

## Architectural decisions and trade-offs

| Design decision | Benefit | Trade-off |
| --- | --- | --- |
| Offline statistical aggregation | Moves CSV parsing, cleaning, grouping and sorting out of the online request path. | New source data and methodology changes require regeneration. |
| Age-partitioned JSON | Serves multiple metrics and cohorts from a single age-specific load. | A cold request incurs disk access, checksum verification and deserialization. |
| Lazy, process-local cache | Reuses deserialized partitions for subsequent queries. | Each application instance warms independently, and memory grows as partitions are accessed. |
| Distinct ECDF breakpoints | Preserves ties and permits O(log U) percentile lookup. | Returning the complete curve for visualization requires O(U) serialization and client-side rendering. |
| Versioned snapshots with SHA-256 | Identifies the exact source and generated artifacts and detects mixed or modified age files. | Refreshes require coordinated snapshot transfer and a process restart. |
| Server-rendered MVC | Provides a straightforward request lifecycle, accessible forms and indexable public pages. | Each calculation produces a server-rendered response. |

The cached binary search is O(log U). Cold loads scale with the size of the selected JSON artifact, and chart serialization scales with the number of plotted breakpoints. End-to-end latency also depends on deployment resources and network conditions.

## Reliability and operations

- **Provenance.** `dataset-manifest.json` records the original export date and revision, source and artifact SHA-256 hashes, methodology version, generation time and exclusion counts. The public methodology page and dataset attribution use the active manifest.
- **Data quality.** The generator's regression tests cover cohort boundaries, invalid bodyweight, ties, sparse distributions, manifest integrity, schema invariants and artifact deserialization performance. The local December 2026 snapshot passed validation of all 15 age partitions and their manifest hashes. Regenerating those partitions requires the separate source CSV.
- **Runtime verification.** Ranker's regression tests cover forward and inverse lookups, age and weight-band boundaries, cohort and metric selection, kg/lb equivalence, insufficient data, input validation, manifest integrity and cache consistency. The tests use small, independent synthetic JSON snapshots. Local HTTP integration checks also cover calculator results, dataset attribution and the methodology route.
- **Observability.** ASP.NET Core logs request method, path and response status. Azure Application Insights provides server-side monitoring, and `/health` exposes application availability.
- **Hosting and privacy.** Cloudflare provides edge security and CDN services, and Azure hosts the application. Artifacts stay outside `wwwroot`. All calculator forms submit by POST. Legacy powerlifting links can still contain measurements. See [response privacy](docs/ARCHITECTURE.md#response-privacy) and the [privacy notice](https://rankmylift.com/privacy).

## Technology stack

| Area | Technology |
| --- | --- |
| Application | C#, .NET 10, ASP.NET Core MVC, Razor |
| Frontend | Server-rendered HTML, CSS, JavaScript and an interactive SVG step chart |
| Data layer | Versioned JSON, `System.Text.Json`, `ConcurrentDictionary`, SHA-256 |
| Hosting and monitoring | Azure App Service, Azure Application Insights, Cloudflare |
| Offline processing | .NET 10, CsvHelper |
| Testing | xUnit, synthetic artifact fixtures and in-process MVC checks |

### Repository structure

```text
GymRanker.Presentation/
├── Controllers/        MVC request handlers
├── Models/             Input DTOs and view models
├── Views/              Calculator, results, methodology and privacy
├── wwwroot/            Styles, scripts and static assets
└── Data/               Local competition, grip, military and repetition folders

GymRanker.BLL/
├── Services/           Query engine and business services
├── Models/             Artifact contract and query result types
└── Utils/              Cohort normalization

GymRanker.Tests/        Statistical, integrity and controller regression tests
└── Fixtures/           Synthetic lift curves and frozen reference snapshots

GymRanker.Domain/       Earlier persistence entity and repository abstraction
GymRanker.DAL/          Earlier EF Core persistence and migrations
docs/                  Architecture, methodology and roadmap
```

The active .NET 10 solution builds `GymRanker.Presentation`, `GymRanker.BLL` and `GymRanker.Tests`. The earlier persistence projects are retained separately in the repository.

## Automated regression tests

```powershell
dotnet test GymRanker.sln
```

The xUnit suite uses synthetic curves, two small age-specific JSON fixtures and the reviewed reference tables. It exercises the BLL's actual artifact reader and query methods, DTO data-annotation validation, and MVC controller actions with the real business service. The default suite uses no operational datasets or external services. A small frozen release in `GymRanker.Tests/Fixtures/References` keeps these tests reproducible on a fresh checkout. Only the test project references it. To exercise installed files, set `GYMRANKER_REFERENCE_DIR` to the absolute path of the folder containing the three reference directories before running the tests. Review snapshot-specific assertions when figures change.

| Area | Coverage |
| --- | --- |
| Percentile queries | Exact values, between-value lookups, bounds, all-tied distributions, cohort resolution and metric sample counts |
| Target weights | First qualifying breakpoint, tied ranks, rounding to 2.5 kg or 5 lb, rank at the rounded weight, goals already reached and all 100 whole percentiles in both units |
| Cohort normalization | Every age and weight-band transition and strict super-heavyweight boundaries |
| MVC and validation | Equivalent kg/lb inputs, sparse and unavailable curves, valid zero percentiles and preserved invalid form inputs |
| Provenance and caching | Matching and modified artifacts, unsupported manifests, missing files, legacy snapshots, cache consistency and active methodology metadata |
| Reference tools | Grip thresholds, score steps, recruit ties, test alternatives, missing entries, time precision and country boundaries |
| Rendered pages | Navigation, canonical links, metadata, form safety, input validation and private responses |

## Running locally

Prerequisites are a .NET SDK capable of targeting `net10.0` and a generated dataset snapshot from [Gym Calculator](https://github.com/danielsar123/gym-calculator).

```powershell
dotnet restore GymRanker.sln
dotnet build GymRanker.sln
```

Place the age-specific JSON files and `dataset-manifest.json` under `GymRanker.Presentation/Data/Percentiles`, or configure an external snapshot directory. For the other four tools, install the [reference folders](#fitness-reference-folders) or point `References__BaseDir` at a staged set.

```powershell
$env:Precomputed__BaseDir = 'C:\data\percentiles\2026-12-26-a3d94123'
dotnet run --project GymRanker.Presentation/GymRanker.Presentation.csproj
```

The default artifact pattern is `precomputed_{ageClass}.json`. The reader substitutes the normalized age key, for example `precomputed_24_29.json`. Local and published datasets are supplied separately from the Git checkout.

| Route | Function |
| --- | --- |
| `GET /` | Strength percentile calculator |
| `GET /bench-press-percentile-calculator` | Bench press calculator, competition targets and paused bench guidance |
| `GET /squat-percentile-calculator` | Squat calculator, competition targets and depth guidance |
| `GET /deadlift-percentile-calculator` | Deadlift calculator, competition targets and stance coverage |
| `POST /LiftStats/SpecificPercentile` | Individual lift calculation, with GET support for saved links |
| `POST /LiftStats/GlobalPercentile` | Wilks or DOTS calculation, with GET support for saved links |
| `GET/POST /grip-strength` | Bilateral grip bands and tables |
| `GET/POST /push-up-pull-up-calculator` | Marine Corps event options by age and scoring table |
| `GET/POST /push-up-pull-up-calculator/recruits` | Continuous push-ups and vertical pull-ups in young Norwegian recruits |
| `GET/POST /military-fitness-calculator` | Five independent fitness tests |
| `GET /methodology` | Calculation methodology and active dataset provenance |
| `GET /privacy` | Privacy notice |
| `GET /health` | Application health endpoint |

### Local data refresh

1. Generate a complete dated snapshot from an official OpenPowerlifting export using Gym Calculator.
2. Validate its schema, metric counts, manifest hashes and deserialization performance.
3. Supply the complete snapshot to the application with its matching manifest.
4. Restart the application to load the new version, then verify representative percentile results, the `/methodology` figures and `/health`.

### Fitness reference folders

The reference files stay outside `wwwroot` and Git, as with powerlifting. Each folder has its own `dataset-manifest.json`. Ranker reads the files on first use and keeps the validated results in memory.

| Directory under `GymRanker.Presentation/Data` | Files alongside the manifest |
| --- | --- |
| `GripStrength` | `grip-v1.json` |
| `Military` | `military-v1.json` |
| `Repetitions` | `usmc-v1.json` and `norwegian-recruits-v1.json` |

From the sibling Gym Calculator checkout, use the existing CDC inputs and a new staging path. The command leaves the competition data untouched.

```powershell
dotnet run --project src/DataGenerator -c Release -- references Data/CDC-US artifacts/next/references
```

Check the sources, thresholds and file hashes using Gym Calculator’s `docs/DATA-CONTRACT.md`. From the Ranker root, the following runs the suite and local app against the staged files without overwriting the installed release.

```powershell
$env:References__BaseDir = (Resolve-Path -LiteralPath '../gym-calculator/artifacts/next/references').Path
$env:GYMRANKER_REFERENCE_DIR = $env:References__BaseDir
dotnet test GymRanker.sln
dotnet run --project GymRanker.Presentation
```

For the default installation, copy the three verified directories intact under `GymRanker.Presentation/Data` and clear the two overrides in the launch shell. Keep the previous release available for rollback. A compatible refresh of one folder requires its full file set, matching manifest and a process restart. You can change data without recompiling the web application. If running from build output, refresh its active data directory or use the external root. Keep raw participant files in the offline project.

Missing or incompatible references return HTTP 503 on the affected tool. Both repetition pages rely on the same set. The powerlifting configuration and the other folders remain independent.

## Documentation

- [Architecture and operations](docs/ARCHITECTURE.md)
- [Statistical methodology](docs/METHODOLOGY.md)
- [Grip protocols and candidate U.S. sources](docs/US-FITNESS.md)
- [Push-up and pull-up scoring, research and attribution](docs/PUSH-PULL.md)
- [Five military tests and refresh checks](docs/ARCHITECTURE.md#military-fitness-comparison)
- [Search strategy and evaluation](docs/SEO.md)
- [Product and engineering roadmap](docs/ROADMAP.md)
- [Offline data pipeline and artifact contract](https://github.com/danielsar123/gym-calculator)

## Attribution

RankMyLift uses publicly available powerlifting competition data from the [OpenPowerlifting project](https://www.openpowerlifting.org/). The [OpenPowerlifting Data Service](https://openpowerlifting.gitlab.io/opl-csv/bulk-csv.html) provides the source exports and documentation.

[Source and reuse notes](docs/METHODOLOGY.md#source-and-reuse-review) distinguish the public-domain competition data, survey reporting conditions, licensed study adaptation and factual use of official rules.
