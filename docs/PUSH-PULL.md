# Push-up and pull-up benchmarks

## Recommendation

Start with the USMC event comparison. It answers a specific question for people preparing for the Physical Fitness Test (PFT) and gives them a measurable reason to return after training. Keep the observed recruit comparison on a distinct page with its own protocol and population. Neither source supports ranking all adults by age. No verified, freely reusable national adult distribution for both standard movements emerged from this review.

| Opportunity | Audience, search intent and differentiation | Evidence, cost and priority |
| --- | --- | --- |
| [USMC event comparison](/push-up-pull-up-calculator) | Candidates and Marines searching “USMC pull-ups vs push-ups points” or “PFT push-ups minimum by age”. [USMilitary.app](https://usmilitary.app/marine-pft-calculator/) covers the complete test. The focused tool shows the next score increase and the least reps required to beat the alternative. | Published rules, low computation cost. First choice. Maintain when orders change. |
| [Recruit comparisons](/push-up-pull-up-calculator/recruits) | People searching for typical overhand pull-up counts or continuous push-up medians. [Strength Level push-ups](https://strengthlevel.com/strength-standards/push-ups) and [pull-ups](https://strengthlevel.com/strength-standards/pull-ups) serve lifter comparisons. A defined entry test with recorded zero counts and named cohorts offers a different comparison. | Moderate utility. Low implementation cost using published quartiles. Limited age coverage and selected participants. Second choice. |
| General adult percentiles by age, sex and weight | Broader “how many should I be able to do” queries are plausible. A generic rank would require a sample representative of the intended users, consistently tested movements, enough respondents and transparent uncertainty. | High research cost. Defer until a suitable distribution is verified. Never infer a distribution from mean performance, scoring thresholds or another exercise. |

These are hypotheses from a qualitative review of search results and live competing pages. There are no verified keyword volumes, conversion figures or traffic forecasts. Before a release, ask users to distinguish the two-minute event from a continuous set and to interpret a tied result. After an owner-led release, compare nonbrand impressions, clicks, CTR, devices and query mix by canonical page over matched 28-day windows in [Search Console](https://support.google.com/webmasters/answer/7576553?hl=en). Check total organic clicks across the site for displacement. Use only aggregate diagnostics if available for completions. Clicks and repeated calculations cannot establish unique users or retention.

## Standards and scoring

The source is the U.S. Marine Corps [MCO 6100.13A, Administrative Change 5](https://www.marines.mil/Portals/1/Publications/MCO%206100.13A%20W%20ADMIN%20CH-5%20%28SECURED%29.pdf?ver=_Cd9D-v4wfAiMrAXq3Y-Mw%3D%3D#page=34), enclosure 1, chapter 2, section 5 and table 2-2. Under the [2026 update](https://www.marines.mil/News/Press-Releases/Press-Release-Display/Article/4363803/marine-corps-announces-updated-physical-fitness-standards/), combat arms Marines follow the male age table regardless of sex. Their 210-point requirement applies across the full PFT. Other Marines use the sex and age tables. Recheck current orders and exceptions before public use.

* Eight age groups from 17–20 through 51+ and two scoring tables. The field selects a band. No age extrapolation below 17.
* In two minutes, push-ups must reach upper arms parallel to the ground or deeper and return to full extension. The body moves together. Rest only in the permitted raised position. Pull-ups begin in a motionless hang with both palms oriented the same way, clear the bar with the chin, and return to full extension without kipping or kicking. The pull-up set is untimed.
* These are rules. Sample sizes, survey weights and percentiles do not apply. Below minimum returns an explicit status. A blank event is skipped. At or above maximum, cap push-ups at 70 points or pull-ups at 100. A score is never the sum of both events.
* Inside the interval, use the minimum points plus the nearest integer to (reps − minimum reps) × (maximum points − minimum points) / (maximum reps − minimum reps), rounding midpoint ties upward. This implementation reproduces all 789 published in-range scores. The printed table is authoritative. Search ascending valid counts for the first strictly higher score. A plateau can require more than one additional rep.
* Use factual thresholds and original explanatory text. See the [U.S. Copyright Office guidance on facts and methods](https://www.copyright.gov/help/faq/faq-protect.html) and [17 USC §105](https://www.law.cornell.edu/uscode/text/17/105). No insignia or endorsement is implied. This tool does not determine eligibility, certification or full-test passage.

## Measured benchmarks

Anders Aandstad, [Temporal changes in physical fitness in Norwegian male and female military conscripts between 2006 and 2020](https://pmc.ncbi.nlm.nih.gov/articles/PMC10100210/#sms14238-fig-0004), Scandinavian Journal of Medicine & Science in Sports 33 (2023), 36–46. © 2022 the author. [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/). Adaptation selects the latest sex-specific quartiles in panels 4A and 4C, presents them as comparison thresholds and rephrases the protocols. The licence covers the publication. The study’s participant records are restricted.

| Test | Men P25 / P50 / P75 | Women P25 / P50 / P75 |
| --- | --- | --- |
| 2016 continuous push-ups | 19 / 27 / 35 | 3 / 10 / 16 |
| 2020 vertical pull-ups | 4 / 8 / 12 | 0 / 0 / 1 |

The 105,100 entrants were 17–29 and centered around age 19. Figure 1 reports 70,152 valid push-up observations across 2006–16 and 100,284 pull-up observations across multiple years and protocols. These totals cannot serve as the denominator for any one year, sex or movement. Figure 4 does not list those cell counts. Injuries, sickness, conflicting duties, data cleaning and changing military selection contribute to incomplete or selective coverage. The study is a descriptive cohort analysis. There is no national survey weighting to apply.

Push-ups were continuous and untimed, reaching the examiner’s flat hand on the ground and returning to arm extension. Vertical pull-ups used an overhand beam grip, full extension and chin clearance. Women performed a horizontal version before 2017. From 2017 those unable to perform a vertical repetition could try horizontal pulls. The tool uses only vertical cutoffs from 2020 and treats zero as observed. The article reports 72% of women tested in 2020 could not do one vertical rep. Zero therefore meets two published cutoffs without identifying an exact rank. There is no interpolation, composite score or cross-protocol conversion.

## Other sources reviewed

* The [2017 Marine Corps averages](https://www.hqmc.marines.mil/Portals/61/PFT%20Averages%202017%20%28Jan-Aug%29%20New%20Age%20Groups.pdf?ver=RwzGGaGY5dhbC9BovgGm2g%3D%3D) offer historical context by age and sex. Members choose an event and total membership does not give the denominator per exercise. No empirical percentiles follow from these means.
* [Dawes et al.](https://doi.org/10.1186/s40557-017-0173-0) report one agency’s highway patrol fitness tests. Table 5 includes groups of 82, 198, 246 and 52 men aged 20–29 through 50–59 doing one-minute push-ups to a fist. This might support an occupational explainer. Recheck the derivation of reported ranks before any implementation.
* [Army hand-release push-ups](https://www.army.mil/aft/) involve a different movement. An Army-specific points tool would require independent rules and validation.
* The existing [CDC modified pull-up file](https://wwwn.cdc.gov/Nchs/Data/Nnyfs/Public/2012/DataFiles/Y_MPX.htm) covers ages 5–15 doing a horizontal low-bar test. It contains 1,310 recorded counts, including 318 zeros, and 35 missing results. An age-appropriate reference would require the separate youth exam weight and survey design. It cannot calibrate vertical pull-ups.
* [German MoMo](https://www.frontiersin.org/journals/public-health/articles/10.3389/fpubh.2020.00458/full) uses a timed youth push-up variation. [Chinese school fitness research](https://www.frontiersin.org/journals/nutrition/articles/10.3389/fnut.2021.770349/full) includes vertical pull-ups for adolescent boys. Neither fits general adult comparisons.

## Local review

The two small rule sets live in `GymRanker.BLL/Services/RepetitionBenchmarks.cs`. No participant-level import, additional dataset, new package or pipeline change is required. Keep future source changes paired with revised attribution, checks and cutoff tests. The MVC controller keeps the two protocols on separate routes with independent forms. GET pages include canonical URLs, server-rendered tables, source links, structured data and sitemap entries. POST responses retain form state, disable caching and carry `noindex, follow`. A security cookie protects the form. User counts stay out of query strings and there is no new tracking service.

Build and test with `dotnet build GymRanker.sln` and `dotnet test GymRanker.sln`. Configure the existing powerlifting snapshot as described in the README to exercise the other tools. Verify that male 21–25 gives a tie for 87 push-ups and 14 pull-ups, that 15 pull-ups win with 73 points, and that a blank differs from zero. Check invalid submissions, captions, small screens and both source links. If combining with other feature branches, reconcile changes to the shared layout, home links, privacy copy and sitemap.
