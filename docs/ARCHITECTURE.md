# Architecture and operations

## Powerlifting request flow

Shared calculator settings live in [CalculatorConstants.cs](../GymRanker.BLL/CalculatorConstants.cs). This class defines input bounds, conversion factors, formula coefficients, rounding increments, reference filenames and public paths. The server passes the selected conversion and target settings to the chart and slider in the rendered result. Keep the static sitemap in sync when changing paths. Test expectations stay independent of the constants so changes to published behavior are visible.

The root route uses `LiftStatsController.Create` with defaults for global calculation. The two lift forms post to `GlobalPercentile` and `SpecificPercentile`. Their POST actions bind only form fields and share calculation logic with the GET actions for existing result links. MVC model validation runs before lookup. Invalid requests reconstruct the form to retain input state.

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
| `References:BaseDir` | Directory containing GripStrength, Military and Repetitions. Defaults to `Data`. Relative paths resolve against the web content root. |
| `Logging:LogLevel` | Standard ASP.NET Core logger filters; console and debug logging are configured in startup. |

The web project copies the four private data folders into build and publish output. Each folder carries its own manifest. The operational files are ignored by Git and sit outside the public static-file directory. An external reference root overrides the three fitness directories together. `Precomputed:BaseDir` still selects only the competition snapshot.

The privacy notice at `/privacy` describes Azure hosting, server-side Application Insights monitoring and Cloudflare security/CDN. Verify actual upstream logging, retention and caching rules with the owner before release. Never store credentials or environment-specific secrets in Git.

## External fitness references

`ReferenceServices` registers the three BLL readers as independent singletons. Each loads on demand. Controllers and Razor views use the same singleton, so both the public tables and submitted comparisons reflect the same values. Request handling performs no survey joins or external downloads.

`ReferenceDataset` checks schema version 1, the dataset name and the exact set of expected keys in `ArtifactSha256`. The code selects known filenames. Each file is read once, hashed over its exact bytes and deserialized from that same buffer. The manifest detects incomplete or mixed releases. Its hashes cannot prove the authenticity of a replacement set, so review sources and protect write access to these folders.

- `GripReference` checks the four source digests for format, all 12 group keys, increasing thresholds and a 200-person minimum.
- `MilitaryComparison` checks country coverage, movement keys and units, required groups, positive targets and HTTPS source links.
- `RepetitionBenchmarks` verifies both files against the same manifest before exposing either. It checks paired age bands, point scales, sex groups, attribution and ordered quartiles. A zero can be a valid measurement or cutoff.

On missing, corrupt or unsupported data the MVC filter logs the failure and shows a temporary HTTP 503 page with `no-store` and `noindex, follow`. No built-in data is substituted. Other datasets continue working. The health endpoint measures application liveness. Smoke-test each calculator separately. Restart the process after a [refresh](../README.md#fitness-reference-folders) to replace cached values.

## Shared web experience

The [grip strength calculator](US-FITNESS.md) uses a dedicated GET and POST at `/grip-strength`. The BLL loads the versioned NHANES quartiles once, independently of the competition manifest. The form posts two hand readings, age band, units and sex category. Its personal responses disable caching and indexing. The public reference tables render without scripts.

The [repetition calculators](PUSH-PULL.md) read published scoring rules and selected research thresholds from `Data/Repetitions`. Their public GET routes serve distinct reference tables, while private POST responses calculate a result for the selected protocol. These small references are independent of the competition snapshot.

- `_RankLayout.cshtml` provides a skip link, responsive navigation, metadata, shared attribution and the footer. `_Explore.cshtml` links to related tools. Each landing page names the relevant source and comparison. See [search strategy](SEO.md) for the canonical routes.
- Calculator forms offer an optional mouse keypad through `_Keypad.cshtml`, `keypad.js` and `keypad.css`. It uses the field label, input mode and active unit. **Next field** applies the current entry and moves to the next visible measurement in the same form. **Done** applies the entry and closes the keypad. Escape or the close button discards only the current edit. The original submit button sends the form for server validation. Without JavaScript or modal dialog support, the native fields and submit button remain usable.
- `CanonicalPublicPaths` normalizes known public GET and HEAD aliases before MVC. A fixed destination consolidates the www host, case and trailing slashes with a permanent redirect. Personal result paths and POSTs stay on their original origin. Keep the route list, sitemap and metadata tests in sync.
- The three `LiftGuide` routes and homepage share `_SingleLiftForm`. Each guide fixes one lift and defaults to raw, tested results. The same result action handles all submissions. The public tables and worked examples are present in the initial HTML.
- `LiftStandards` caches a table per lift for the lifetime of the active reader. It reads only the ages 30–34 partition, enumerates existing weight bands and skips groups with fewer than 30 results for the lift. `LiftTargetCalculator` computes each unit independently. Example ranks include ties. Dates come from the active manifest. No personal inputs enter this cache. Unreadable or mismatched artifacts return a non-indexable HTTP 503 on the affected guides.
- `Create.cshtml` keeps the lifting forms at the root. `Result.cshtml` renders the rank and comparison even without JavaScript. The initial target comes from `_LiftTarget.cshtml`. The selector in `lift-target.js` sends a `targetchange` event to `ecdf-chart.js`. A local SVG step plot supports pointer exploration, keyboard input and toggling series without a chart library or CDN request.
- `_ResultNote.cshtml` exposes a selectable summary. `rank-shell.js` handles the navigation menu and writes the text to the clipboard only on request. No score is saved to a profile, sent to another service or encoded into a new share link.
- `MethodologyController` supplies the active competition manifest and cleaning counts to `/methodology`. The same page links to survey protocols, scoring rules and the limitations of the five test comparisons.

### One-rep max calculator

`RepMaxController` serves `/one-rep-max-calculator`. The public GET and HEAD route includes an example chart. The antiforgery-protected POST binds only form fields, keeps submitted weights out of links and returns a non-indexable, non-cacheable page. The controller reads decimal loads without grouping separators. Both weights use the selected unit. The form accepts 0.01 to 2,500 with up to two decimal places as input limits, independent of human performance.

`RepMaxEstimate` in the BLL uses the [Brzycki equation](METHODOLOGY.md#one-rep-max-and-rep-chart). It requires no reference file, generator step or remote call. The public example and personal results use the same calculation. The server renders the form, chart, explanation and optional training note. The shared keypad enhances the native fields.

For local verification, try 80 kg for 5 reps and a second weight of 85 kg. Expect 90 kg and 3 reps. A 100 kg set of 5 should give a 112.5 kg single. Check a single in pounds, omitted and out-of-range second weights, and rejection of 11 reps. Confirm the initial page shows an example and the result has no canonical URL.

### Response privacy

All calculator forms use POST and antiforgery tokens. New submissions keep inputs out of the URL. Older lift result GET links can expose measurements in browser history and upstream diagnostics. Use the selectable training note to share a new result. Keep request bodies, query strings and cookies out of logs. Verify edge cache rules respect `no-store` on forms and results. The app sets `Referrer-Policy: no-referrer`.

Use HTTPS outside Development. Antiforgery cookies use HttpOnly, SameSite Strict and Secure, with an exception for HTTP in Development. The host must pass the original HTTPS scheme correctly to ASP.NET Core. Ordinary validation errors retain form fields. With a missing or stale token, `ExpiredFormAttribute` returns HTTP 400 and a link to a fresh form. Personalized responses and errors use `no-store` and `noindex, follow` without public canonical, application or social metadata.

`CalculatorSecurity` applies response headers before redirects and static files. The content security policy allows local assets, rejects framing and restricts form submissions to the same origin. A fresh nonce in each HTML response policy supports [Cloudflare JavaScript Detections](https://developers.cloudflare.com/cloudflare-challenges/challenge-types/javascript-detections/). Verify the effective policy, challenge behavior, chart and forms at the edge. No report collector receives page URLs.

For missing or damaged data during a request, the affected calculator returns a temporary 503. Unexpected production errors use a standalone 500 page that depends on neither MVC nor the active dataset. A malformed startup manifest can still prevent application startup. Check all manifests and test an actual calculation on each tool, since `/health` checks only liveness.

## Military fitness comparison

`MilitaryController` serves `/military-fitness-calculator`. The indexable GET includes five expandable standards tables, event instructions, source credits, reuse links and WebApplication structured data. The sitemap and home page link to this URL. The form works without JavaScript. Its POST uses antiforgery protection, form-only input binding and a security cookie. Results, examples and invalid submissions have `noindex, follow`, no canonical link and a no-store response. The action adds no application log of the submitted measurements or persistent user profile.

The BLL reads `Military/military-v1.json` from Gym Calculator’s `references` export. The producer's `docs/MILITARY.md` records the sources, review, limits of reuse and refresh procedure. There is no dependency on record-level fitness data, percentile curves or a request-time external service for this comparison.

Times and holds use whole seconds internally. Agility drops hundredths, so 17.19 seconds becomes 17.1. The gap is the excess over a maximum or the shortfall below a minimum, bounded below by zero. A blank leaves the gap unknown. Zero reps is a measurement. The US upper-body group accepts either event. A low result on one with the alternative blank leaves that group incomplete. All required groups must be met to count a test. Any definitely missed group puts a test below target, even if another group is incomplete. The page reports missing groups separately and puts entirely unattempted tests last.

### Review examples

- Select **Try an example**. The US and New Zealand meet all targets. The UK needs five seconds off the run and Brazil six off the swim. Spain lacks an agility result. Enter 15.49 there to meet Spain's male limit after truncation.
- With only a 12:00 run over 2.4 km and 15 NZ press-ups on the male table, New Zealand meets both targets. Brazil still needs a swim. The US 1.5 mile run remains blank.
- Check malformed times, zero reps, the US fallback, specialist fields and exact boundaries for both tables. Inspect narrow phone layouts and expand the event tables. Recheck that all POST responses keep inputs out of URLs and search indexes.

## Verification workflow

1. Run `dotnet test GymRanker.sln` and build the application. The `GymRanker.Tests` project uses isolated, synthetic age-specific artifact snapshots and covers the BLL query engine, normalization, manifest integrity, DTO validation and MVC controller actions. `PlatformTests` starts the app locally against fixtures, checks rendered metadata, verifies both successful and rejected form submissions and checks indexing and cache headers.
2. Exercise `/`, `/methodology`, `/privacy` and `/health` plus the global and specific calculator actions through the form. Check the methodology's dataset figures against the active manifest and exercise representative calculator age boundaries, sexes, cohorts, equipment and both units when relevant.
3. Compare specific and global results with the artifact's expected inclusive ECDF step, metric counts and chart axes. Verify insufficient-data and invalid-input responses.
4. For changes affecting the artifacts, use the generator's unit, artifact and performance tests and test the consumer with the intended new files. For the corrected December 2026 measured-bodyweight snapshot, local requests at the male 120/120.01 kg and female 84/84.01 kg boundaries and a global DOTS request matched independently calculated results and metric sample counts. Check the cold-file load and subsequently cached-query behavior when performance is relevant.
5. Check the [grip examples](US-FITNESS.md#what-the-page-does), [repetition examples](PUSH-PULL.md#local-review) and military examples above. Follow the [page checks](SEO.md#verification). On phone and desktop, test the skip link, keyboard menu and Escape, validation, chart arrows and Home/End, load changes, copy fallback and form recovery. Inspect the text and tables with scripts off.
   - Use the mouse alone to enter a decimal lift in pounds, two grip readings, a blank push-up count with zero pull-ups and a run time of `12:30`. Check that the keypad skips closed specialist events, cancellation keeps the original value and submission happens only after clicking the form button.

The Ranker regression suite exercises the online consumer independently of the raw OpenPowerlifting dataset and complements the generator's unit, artifact and performance validation. Local HTTP and browser checks verify routing, rendered output and indexing metadata. For each target, the tests verify that the displayed weight reaches the requested percentile and that one increment less (2.5 kg or 5 lb) falls short.
