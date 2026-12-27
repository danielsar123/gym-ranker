# Gym Ranker agent guide

## Project context

This is the public RankMyLift web application, an evidence-based strength and fitness benchmarking platform in development and a personal engineering portfolio project. The companion `gym-calculator` repository creates the offline data artifacts. Both repositories are siblings under `C:\Users\daned\source\repos` on the user's Windows machine.

Read [README.md](README.md) for setup, [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md) for implementation and operational context, [docs/METHODOLOGY.md](docs/METHODOLOGY.md) for the calculation methodology, and [docs/ROADMAP.md](docs/ROADMAP.md) for research-backed feature priorities. For statistical, schema or public methodology changes, also read `../gym-calculator/docs/METHODOLOGY.md` and `../gym-calculator/docs/DATA-CONTRACT.md` if the companion checkout is accessible. Verify that the public methodology describes the deployed artifact snapshot and its actual cleaning rules.

## Working in the codebase

- `GymRanker.Presentation/Program.cs` configures MVC, precomputed data, DI, request logging and `/health`.
- `Controllers/LiftStatsController.cs` handles global and specific percentile GET requests, DTO validation, unit conversions and result view models.
- `GymRanker.BLL/Services/PrecomputedStats.cs` is the singleton artifact reader and query engine. `LiftAnalysisService.cs` wraps statistical lookups. Both currently use the `GymCalculator.BLL.Services` namespace.
- `GymRanker.BLL/Models/` mirrors the generator's JSON schema. `Utils/AgeClassHelper.cs` and `WeightClassHelper.cs` normalize cohort selections.
- `GymRanker.Tests` contains focused BLL, cohort, manifest, input-validation and MVC controller regression tests. Its synthetic JSON fixtures are independent of generated production datasets.
- The Razor UI lives under `GymRanker.Presentation/Views/LiftStats` and `Views/Shared/_RankLayout.cshtml`. The related scripts and styles are in `wwwroot/js` and `wwwroot/css`.
- `GymRanker.Domain` and `GymRanker.DAL` contain the older EF Core model and repository. Confirm the active request flow before using them for new features.

## Implementation and verification

- Preserve the offline-generation and in-memory lookup architecture for compatible features. Place reusable statistical/business logic in the BLL and presentation work in controllers, views and assets.
- Keep the generator's artifact models, keys and cohort semantics compatible with the consumer. Inspect both repositories for schema or methodology changes and validate old and new artifacts as applicable.
- Deploy the dataset manifest with its matching percentile files. Source version details displayed in the UI must come from the snapshot configured for `PrecomputedStats`.
- Preserve inclusive ECDF behavior, metric sample counts, kg/lb conversion and the existing insufficient-data result. Test boundaries, ties, unknown cohorts, sparse samples and invalid inputs when relevant.
- Keep statistical claims tied to the actual comparison population and dataset release. Explain competition records, repeat athletes, denominators and limitations clearly. Verify methodology and licensing before introducing new datasets.
- Write repository documentation and website copy in publication-ready language. Keep drafting notes, chat references and model names out of public-facing material.
- Maintain the existing RankMyLift visual language and responsive, accessible forms and charts. Preserve form state and server-side validation when expanding user flows.
- For SEO work, use existing metadata and layout patterns, clean indexable tool/methodology pages, and appropriate sitemap/internal links. Preserve the `noindex, follow` policy for personalized result and invalid-input pages.
- Consider current privacy disclosures and diagnostics when adding fields, telemetry, cookies or external services. Avoid exposing raw datasets or deployment credentials. Store artifacts outside `wwwroot`.
- Run `dotnet test GymRanker.sln` for the automated regression suite and verify changed routes with representative inputs. Extend focused regression coverage when statistical, validation or integration behavior changes.
- Keep production configuration and deployment changes within the requested scope. Update the architecture or roadmap documents if implementation status or assumptions change.
