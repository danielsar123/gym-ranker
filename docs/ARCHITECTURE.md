# Architecture and operations

## Request flow

The root route uses `LiftStatsController.Create` with defaults for global calculation. Two GET actions handle calculation queries, `GlobalPercentile(GlobalProfileDto)` and `SpecificPercentile(SpecificProfileDto)`. MVC model validation runs before lookup. Invalid requests reconstruct the form to retain input state.

The specific-lift action converts pounds using `2.20462 lb/kg`, maps the user's age and bodyweight to bucket keys, and resolves the selected tested group, equipment and lift. The global action uses age, sex, metric and supplied Wilks/DOTS value. Both call `LiftAnalysisService`, which delegates to `PrecomputedStats` and returns `PercentileSeriesResult` containing the percentile, arrays and metric sample count. The controller produces `PercentileResultViewModel` and checks for nonempty arrays and a sample count of at least 30. `Result.cshtml` and `ecdf-chart.js` render the result.

Current valid specific-lift options are Bench, Squat, Deadlift; kg or lb; Tested or Untested; and All, Raw, Single-ply or Multi-ply. Global metrics are Wilks and Dots. Inspect the DTOs and form markup for the actual input bounds when modifying validation.

## Target percentiles

For single lifts with at least 30 observations, `LiftTargetCalculator` uses the same `PercentileSeriesResult` as the chart. It visits the goals from 1 to 100 in order, advancing through the sorted curve until the cumulative percentage reaches each goal. A single pass over U distinct weights takes O(U + 100) time. Several goals can share one weight when the curve jumps.

The calculator converts the qualifying weight to the submitted unit and rounds up to a multiple of 2.5 kg or 5 lb. It advances through any additional observations at or below that load so the chart shows the actual percentile of the rounded target. The original, unrounded percentile determines whether the lifter has already reached the goal. The result page receives a 100-element array indexed by goal minus one. The slider updates the weight, difference and chart marker locally without another HTTP request. Wilks, DOTS and insufficient-data results omit the selector.

## Offline artifacts

The generator is in the sibling `gym-calculator` repository. Its `docs/METHODOLOGY.md` records the audited calculation methodology, eligibility rules and December 2026 snapshot findings. Its `docs/DATA-CONTRACT.md` describes the producer's schema and integration workflow. The corrected, versioned snapshot `2026-12-26-a3d94123-bodyweight-versioned` uses measured, positive `BodyweightKg` and the same weight limits as the reader's `WeightClassHelper.Bucket`. It retains the existing age-specific JSON schema and keys. The [calculation methodology](METHODOLOGY.md) explains the comparison populations and percentile definitions. The active contract uses one JSON file per age class with the following data hierarchy.

```text
Global[sex] -> DOTS and Wilks curves
Sex[sex].WeightClasses[weightClass]
  Tested / Untested -> Equipment[equipment] -> Bench, Squat, Deadlift curves
MetricCurve -> Count, Values[], Pcts[]
```

Values are sorted, distinct and expressed in kg or the applicable strength score; percentages are cumulative, inclusive and range from 0 to 100. `Count` refers to metric observations including ties. A query uses binary search to select the rightmost value less than or equal to the input. Null or empty curves currently return an empty/zero result. The controller distinguishes them from sufficient observations through its reliability check.

The reader has case-insensitive JSON property matching, normalizes age keys for filenames, strips `kg` from weight class display keys and resolves equipment case-insensitively. The generator has corresponding model types and matching age/weight bin definitions. Changes in this contract need coordinated verification.

`PrecomputedStats` uses a `ConcurrentDictionary<string, PrecomputedAgeClass>` as a lazy, in-process cache. Missing files throw `FileNotFoundException`. A loaded file persists in the process cache until restart. The health endpoint is registered with `AddHealthChecks()` and `MapHealthChecks("/health")`; it currently checks application availability without loading every dataset.

The singleton loads `dataset-manifest.json` from the configured artifact directory at startup when present. The manifest records the OpenPowerlifting export date and revision, source checksum, methodology version, record counts and expected SHA-256 of each age-specific JSON file. Before caching a file, the reader checks its checksum against the manifest and rejects missing or mismatched entries. Older snapshots without a manifest remain readable with an unavailable source date. The data attribution panel in `_RankLayout.cshtml` displays metadata from the same singleton that serves percentile calculations.

## Configuration and deployment context

| Setting | Purpose |
| --- | --- |
| `Precomputed:BaseDir` | Optional artifact directory. Default is `Data/Percentiles` relative to the web application's content root. |
| `Precomputed:FilePattern` | Defaults to `precomputed_{ageClass}.json`. The reader substitutes a normalized age key. |
| `Logging:LogLevel` | Standard ASP.NET Core logger filters; console and debug logging are configured in startup. |

The project file copies JSON under `Data/Percentiles` into build and publish output. The folder is ignored by Git and is outside the public static-file directory. A refresh should validate generated artifacts, introduce the complete intended snapshot including `dataset-manifest.json`, and restart the process to load the updated manifest and files. Verify the deployment-specific artifact location and restart procedure before a production refresh.

The public privacy notice and earlier project conversations identify Azure hosting, server-side Application Insights monitoring, Cloudflare security/CDN and jsDelivr delivery of Chart.js. Exact Azure resources, deployment procedures, retention settings and Cloudflare configuration should be checked in the current environment when relevant. They are not specified in this checkout. Source control should contain neither credentials nor environment-specific secrets.

## Frontend and SEO

The [grip strength prototype](US-FITNESS.md) uses a dedicated GET and POST at `/grip-strength`. The BLL loads the embedded, versioned NHANES quartiles once, independently of the competition manifest. The form posts two hand readings, age band, units and sex category. Its personal responses disable caching and indexing. The public reference tables render without scripts.

- `_RankLayout.cshtml` manages common branding, page metadata, canonical links, robots tags, structured data and OpenPowerlifting attribution.
- `Create.cshtml` and `Result.cshtml` implement input and result experiences. The `_LiftTarget.cshtml` partial renders the initial target. `lift-target.js` handles changes independently of Chart.js and sends a `targetchange` event to `ecdf-chart.js`.
- `MethodologyController` serves the public `/methodology` page, explaining record eligibility, comparison groups, the inclusive ECDF and sample-size limitations. It passes the active dataset manifest to the Razor view for source version and sequential cleaning counts. The methodology link is available in the footer and calculator help dialog.
- `wwwroot/robots.txt` and `sitemap.xml` define crawl access and list the root page, methodology and privacy notice. Personalized results are marked `noindex, follow`.
- The privacy notice is `/privacy`. Calculator inputs can appear in GET request URLs and diagnostic logs. Browser Application Insights monitoring is described as disabled; server-side monitoring remains enabled. Revisit the notice when the actual data-handling practices change.

## Verification workflow

1. Run `dotnet test GymRanker.sln` and build the application. The `GymRanker.Tests` project uses isolated, synthetic age-specific artifact snapshots and covers the BLL query engine, normalization, manifest integrity, DTO validation and MVC controller actions.
2. Exercise `/`, `/methodology`, `/privacy` and `/health` plus the global and specific calculator actions through the form. Check the methodology's dataset figures against the active manifest and exercise representative calculator age boundaries, sexes, cohorts, equipment and both units when relevant.
3. Compare specific and global results with the artifact's expected inclusive ECDF step, metric counts and chart axes. Verify insufficient-data and invalid-input responses.
4. For changes affecting the artifacts, use the generator's unit, artifact and performance tests and test the consumer with the intended new files. For the corrected December 2026 measured-bodyweight snapshot, local requests at the male 120/120.01 kg and female 84/84.01 kg boundaries and a global DOTS request matched independently calculated results and metric sample counts. Check the cold-file load and subsequently cached-query behavior when performance is relevant.
5. For public page changes, inspect mobile/desktop rendering, metadata, canonical URLs and indexing directives. Confirm the health route responds when the application starts.

The Ranker regression suite exercises the online consumer independently of the raw OpenPowerlifting dataset and complements the generator's unit, artifact and performance validation. Local HTTP and browser checks verify routing, rendered output and indexing metadata. For each target, the tests verify that the displayed weight reaches the requested percentile and that one increment less (2.5 kg or 5 lb) falls short.
