# RankMyLift product and engineering roadmap

## Product direction

Develop RankMyLift into a free, transparent and evidence-based fitness benchmarking platform. Users should be able to understand their current performance, compare themselves with a precisely defined population and discover achievable targets. The project should also demonstrate sound data engineering, backend design, performance, testing and an accessible public web experience as a portfolio project.

## Research baseline

The December 2026 RankMyLift research assessed 21 candidate data resources and 24 feature concepts, including five technical designs, SEO and competitor analysis, and development plans spanning a 50-hour sprint, three months and six months. The assessment identified OpenPowerlifting as the strongest immediate data asset and Statistics Canada's Canadian Health Measures Survey as a candidate for expansion into general-population fitness benchmarks.

The five highest-ranked concepts from the original review are shown below. Actual delivery also depends on protocol quality and reuse permissions. Scores and development effort are qualitative estimates subject to source review and implementation planning.

| Rank | Concept | Research score | Estimated effort |
| --- | --- | ---: | ---: |
| 1 | Next loadable percentile target | 9.20 | 16–24 hours |
| 2 | Competition milestone explorer | 8.85 | 24–36 hours |
| 3 | Grip strength percentile calculator | 8.60 | 16–24 hours |
| 4 | Combined lift balance dashboard | 8.30 | 24–36 hours |
| 5 | Olympic weightlifting benchmarks | 8.25 | 30–46 hours |

## Feature progress

The current platform connects lifting targets, adult grip, repetition comparisons and five military tests. Gym Calculator generates the [external references](ARCHITECTURE.md#external-fitness-references) for each tool. Changes to reference values can be reviewed separately from changes to the scoring algorithms. The [push-up and pull-up tools](PUSH-PULL.md) compare event scores under Marine Corps standards and observed quartiles from a Norwegian conscript study. Broader age-specific population rankings require further evidence.

The [one-rep max calculator](METHODOLOGY.md#one-rep-max-and-rep-chart) estimates the maximum for a set of 1–10 reps and offers the reverse lookup for another weight. Check whether lifters understand the difference between an estimated lift and a competition result when moving between these tools.

### 1. Target percentile calculator

Implemented on the single-lift result page. Lifters choose a percentile from 1 to 100 to see a target weight and how much more they need to lift. Targets round up automatically to a multiple of 2.5 kg or 5 lb. The chart marks that weight in the same comparison group as the original lift.

### 2. Competition milestone explorer

The lift guides now show individual examples, including a 225 lb bench, 315 lb squat and 405 lb deadlift, with competition counts, targets and source details. A future comparison could show how often all three milestones occur in one competition. Joint frequencies require eligible lifts from the same observation and consistent denominators, prepared in Gym Calculator.

### 3. Grip strength percentile calculator

The [U.S. grip calculator and search assessment](US-FITNESS.md) cover adults aged 20 and over. The local page combines each hand’s best reading and reports a survey-weighted percentile band. Priorities before public use include review of uncertainty, measurement comprehension and monitoring plans.

Consider Canadian Health Measures Survey published norms as a separate comparison after reviewing NHANES results. Establish measurement protocol, age/sex reference groups, units, reuse terms, statistical method and how to handle missing benchmark groups. Keep comparison populations explicit, particularly for a general-population survey versus competition records. Related published norms for vertical jumping, flexibility and aerobic fitness are candidates for future investigation.

### 4. Combined lift balance dashboard

Help powerlifters understand how their squat, bench and deadlift profile compares with competitors achieving similar totals. Define the comparison groups and paired distributions offline before building the UI. Explain what a balance comparison measures and its limitations.

### 5. Olympic weightlifting benchmarks

Investigate competition data sources and rules, dataset coverage, reuse rights and appropriate cohorts for the snatch, clean and jerk, and total. Use the established statistical and UI patterns where applicable.

## Cross-cutting priorities

- **Statistical transparency.** Explain percentile semantics, repeat competition records, eligibility, denominator, minimum sample count, dataset version and population. Develop source-specific methodology pages as features mature.
- **Data engineering.** Coordinate new distributions with Gym Calculator, establish versioned provenance and compatibility, and evaluate artifact sizes and generation performance.
- **Engineering quality.** Add targeted statistical regression and web integration coverage as needed, validate configuration and inputs, measure cold/warm lookup latency and memory use, and keep deployment reproducible.
- **SEO and discoverability.** The three lift calculators add weight-class tables and examples to the existing tools. Compare organic clicks and positions for the same nonbranded queries before and after indexing. Check displacement of the homepage and demand for more age coverage using the [measurement plan](SEO.md#measurement).
- **Usability and privacy.** Maintain responsive, accessible interactions, clear units and validation, and appropriate disclosures for calculator inputs and operational telemetry.

## Military fitness comparison

The [five-country calculator](ARCHITECTURE.md#military-fitness-comparison) answers two questions for recreational athletes and prospective applicants. Which published test targets do my current results meet? How much would I need to improve on the rest? It covers one US Marine Corps recruit test, British Army regular infantry, New Zealand Army Induction Day, Spain's 2026 enlisted selection and Brazil's 2026 Naval Academy entrance test. A fitness result cannot predict acceptance.

Review updated recruitment notices at each intake. Ask users with only a run time and a rep count to interpret incomplete results. Retain the limited UK scope pending clarification of broader reuse. See [search strategy](SEO.md) for competitor evidence and measurement.

## Next priorities

1. Resolve the [source review items](METHODOLOGY.md#source-and-reuse-review), particularly survey uncertainty and commercial use. Check the latest military notices and age-table exceptions.
2. Test whether users can explain which population or standard produced their result. Verify mobile and screen-reader use with representative participants.
3. Evaluate search queries and usage before expanding. Prioritize the competition milestone explorer if the existing population and questions support it. Keep youth, treadmill and generic adult repetition rankings out until a defensible and reusable comparison exists.

## Planning practice

Feature planning includes reviewing data availability, defining the intended user experience and statistical methodology, identifying data contract changes and selecting an appropriate verification approach. Priorities and effort estimates evolve as the project develops.
