# RankMyLift product and engineering roadmap

## Product direction

Develop RankMyLift into a free, transparent and evidence-based fitness benchmarking platform. Users should be able to understand their current performance, compare themselves with a precisely defined population and discover achievable targets. The project should also demonstrate sound data engineering, backend design, performance, testing and an accessible public web experience as a portfolio project.

## Research baseline

The December 2026 RankMyLift research assessed 21 candidate data resources and 24 feature concepts, including five technical designs, SEO and competitor analysis, and development plans spanning a 50-hour sprint, three months and six months. The assessment identified OpenPowerlifting as the strongest immediate data asset and Statistics Canada's Canadian Health Measures Survey as a promising first expansion into general-population fitness benchmarks.

The five highest-ranked concepts form the proposed feature sequence. Scores and development effort are qualitative estimates subject to source review and implementation planning.

| Rank | Concept | Research score | Estimated effort |
| --- | --- | ---: | ---: |
| 1 | Next loadable percentile target | 9.20 | 16–24 hours |
| 2 | Competition milestone explorer | 8.85 | 24–36 hours |
| 3 | Grip strength percentile calculator | 8.60 | 16–24 hours |
| 4 | Combined lift balance dashboard | 8.30 | 24–36 hours |
| 5 | Olympic weightlifting benchmarks | 8.25 | 30–46 hours |

## Feature progress

### 1. Target percentile calculator

Implemented on the single-lift result page. Lifters choose a percentile from 1 to 100 to see a target weight and how much more they need to lift. Targets round up automatically to a multiple of 2.5 kg or 5 lb. The chart marks that weight in the same comparison group as the original lift.

### 2. Competition milestone explorer

Show how common meaningful thresholds and combinations of milestones are, such as a 225 lb bench, 315 lb squat and 405 lb deadlift in one competition. Joint frequencies require eligible lifts from the same observation and consistent denominators, prepared in Gym Calculator. Publish useful explanations of cohorts and source provenance alongside interactive tools.

### 3. Grip strength percentile calculator

The [U.S. grip prototype and search assessment](US-FITNESS.md) cover adults aged 20 and over. The local page combines each hand’s best reading and reports a survey-weighted percentile band. Priorities before public use include review of uncertainty, measurement comprehension and monitoring plans.

Evaluate Canadian Health Measures Survey published norms for the first additional data source. Establish measurement protocol, age/sex reference groups, units, reuse terms, statistical method and how to handle missing benchmark groups. Keep comparison populations explicit, particularly for a general-population survey versus competition records. Related published norms for vertical jumping, flexibility and aerobic fitness are candidates for future investigation.

### 4. Combined lift balance dashboard

Help powerlifters understand how their squat, bench and deadlift profile compares with competitors achieving similar totals. Define the comparison groups and paired distributions offline before building the UI. Explain what a balance comparison measures and its limitations.

### 5. Olympic weightlifting benchmarks

Investigate competition data sources and rules, dataset coverage, reuse rights and appropriate cohorts for the snatch, clean and jerk, and total. Use the established statistical and UI patterns where applicable.

## Cross-cutting priorities

- **Statistical transparency.** Explain percentile semantics, repeat competition records, eligibility, denominator, minimum sample count, dataset version and population. Develop source-specific methodology pages as features mature.
- **Data engineering.** Coordinate new distributions with Gym Calculator, establish versioned provenance and compatibility, and evaluate artifact sizes and generation performance.
- **Engineering quality.** Add targeted statistical regression and web integration coverage as needed, validate configuration and inputs, measure cold/warm lookup latency and memory use, and keep deployment reproducible.
- **SEO and discoverability.** Build useful, independently indexable tool pages with unique titles, descriptions, canonical URLs and substantial methodology content. Extend navigation and sitemap as stable public routes are introduced. Keep personalized calculations out of the index. Research search intent and competitor coverage before final page planning.
- **Usability and privacy.** Maintain responsive, accessible interactions, clear units and validation, and appropriate disclosures for calculator inputs and operational telemetry.

## Planning practice

Feature planning includes reviewing data availability, defining the intended user experience and statistical methodology, identifying data contract changes and selecting an appropriate verification approach. Priorities and effort estimates evolve as the project develops.
