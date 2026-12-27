# How RankMyLift compares results

A competition percentile counts records. A survey band describes a weighted sample. A study cutoff describes a selected cohort. A test requirement is a published rule. The tools keep these comparisons separate, even when two use the same units.

## What does a powerlifting percentile mean?

RankMyLift compares your individual lifts or Wilks/DOTS scores with powerlifting competition results from [OpenPowerlifting](https://www.openpowerlifting.org/). Your percentile is the percentage of eligible results in your comparison group that are equal to or below your result.

For example, if 750 of the 1,000 eligible bench press results in your group are equal to or below your bench press, your result is the 75th percentile. Tied results receive the same percentile.

## How much do I need to lift to reach a target percentile?

For a bench press, squat or deadlift, choose a percentile from 1 to 100. We find the lightest recorded lift in your comparison group that reaches your goal, then round up to a multiple of 2.5 kg or 5 lb. If the weight is already an exact multiple, it stays the same.

For example, if the 75th percentile starts at 150 kg, the target in kilograms is 150 kg. That converts to 330.693 lb, so 330 lb falls short and the target in pounds is 335 lb. The chart shows the percentile at the rounded weight.

Your unrounded percentile determines whether you have already reached the goal. Otherwise, the calculator shows the difference between your lift and the target weight.

## One-rep max and rep chart

The one-rep max calculator uses [Matt Brzycki’s 1993 equation](https://brzycki.scholar.princeton.edu/publications/strength-testing-%E2%80%93-predicting-one-rep-max-reps-fatigue) with the [published decimal coefficients](https://pmc.ncbi.nlm.nih.gov/articles/PMC9778339/). Enter the total weight and the number of clean repetitions in one hard set of the same exercise. The estimate assumes no additional clean reps were available. Stopping early can underestimate a maximum. With one rep the calculator simply reports the entered single.

For a set of weight `w` and rep count `r`, define `f(r) = 1.0278 − 0.0278 × r`. The estimated maximum is `w / f(r)`. The weight at another count `n` is `w × f(n) / f(r)`. This calculation works in kg or lb as long as both weights use the same unit. Estimated singles round to the nearest 0.5 kg or lb, with midpoint ties rounded up. If rounding down would put the single below the two-rep weight, the calculator uses the next half unit. Recorded singles keep their original precision. The other rows use the original set and round to the nearest hundredth. The first row, headline, target lookup and training note use the same single.

For a second weight inside the chart, the calculator returns the largest whole rep count whose displayed load meets or exceeds that weight. Entering the original weight returns the recorded rep count. Loads above the one-rep estimate or below the ten-rep estimate receive an explanation without extrapolation. For example, 80 kg for five reps gives about 90 kg for a single and an estimated three reps at 85 kg. These projections never enter competition distributions or percentile calculations.

**Evidence and scope.** [Mayhew and colleagues](https://pubmed.ncbi.nlm.nih.gov/7500624/) compared prediction equations for bench press in men of different training backgrounds. The Brzycki equation performed well for sets up to ten reps. [Reynolds and colleagues](https://pubmed.ncbi.nlm.nih.gov/16937972/) found that five-rep sets predicted bench and leg press strength better than ten- or twenty-rep sets in 70 adults. We apply a conservative 1–10 range across the tool. [Nuzzo and colleagues](https://pmc.ncbi.nlm.nih.gov/articles/PMC10933212/) found variation between individuals and exercises across 269 studies. The rep chart and second-weight estimate follow algebraically from the same equation. Their accuracy for any particular lifter or movement is unknown.

## The competition data

Our December 26, 2026 OpenPowerlifting snapshot (revision `a3d94123`) contains 4,109,267 competition results. After our initial cleaning, 2,489,142 results are eligible for further metric-specific comparisons. These include entries by the same lifter at different meets or in different divisions.

We include results with a positive numerical finishing place, a recorded numeric age, a supported male or female competition category and a valid positive bodyweight in kilograms. Disqualifications, doping disqualifications, no-shows, guest entries and records missing required comparison details are excluded by those rules. The current dataset includes eligible sanctioned and unsanctioned meet results from multiple federations and time periods.

For each individual lift we use the best successful result from the first three attempts. Missing or unsuccessful lifts do not contribute to that lift's distribution. For DOTS and Wilks, we require three successful lifts and a positive score as recorded by OpenPowerlifting.

| Metric | Eligible competition results across all comparison groups |
| --- | ---: |
| Bench press | 2,286,704 |
| Squat | 1,622,687 |
| Deadlift | 1,844,621 |
| DOTS | 1,606,540 |
| Wilks | 1,606,540 |

Your individual result is based on the eligible comparison group shown with it. One competition record can contribute to more than one metric.

## How we choose your comparison group

For bench press, squat and deadlift, we compare results within your age group, sex category, standardized bodyweight band, drug-tested category and equipment selection. We use measured competition bodyweight to group the original competition results in the same way as the bodyweight you enter. This makes the bodyweight comparisons consistent across different federations and historical weight classes.

| Male bodyweight bands (kg) | Female bodyweight bands (kg) |
| --- | --- |
| 59 or less | 47 or less |
| Over 59 through 66 | Over 47 through 52 |
| Over 66 through 74 | Over 52 through 57 |
| Over 74 through 83 | Over 57 through 63 |
| Over 83 through 93 | Over 63 through 69 |
| Over 93 through 105 | Over 69 through 76 |
| Over 105 through 120 | Over 76 through 84 |
| Over 120 | Over 84 |

Wilks and DOTS scores allow comparisons across bodyweight bands within your age and sex group. Results from different tested and equipment categories are pooled for these global score comparisons.

Drug-tested status identifies how the competition result was categorized by the source. It does not identify which individual athletes took a drug test. Equipment categories represent the equipment permitted in competition. The All equipment option combines the available equipment categories within the selected tested-status group.

Some reported ages are approximate. When an age could correspond to two adjacent years, the lower age is used to assign the comparison group.

## Sample size and limitations

Every percentile result shows the number of competition observations used in its selected comparison group. The calculator requires at least 30 eligible observations to display a percentile, so some smaller groups may have insufficient data. The percentile is calculated from the full observed distribution without assuming a normal distribution or extrapolating beyond observed data.

The reference population consists of people who appear in powerlifting competition records. Repeat participation, differences between competitions, missing information and historical coverage can influence the distribution. Your result describes your standing among the eligible competition results, and your gym lifts may differ from competition lifts in technique or rules.

Source data is available from the [OpenPowerlifting Data Service](https://openpowerlifting.gitlab.io/opl-csv/bulk-csv.html). Additional details about its fields and scoring are available in the [upstream data documentation](https://gitlab.com/openpowerlifting/opl-data/blob/main/docs/data-readme.md).

## Grip strength

The [grip calculator](US-FITNESS.md) compares the sum of the best dynamometer reading on each side with historical U.S. NHANES data. Use three alternating trials per hand with at least 60 seconds between efforts on the same side. The reference includes both standing and seated participants. The two-hand total, rounded to 0.1 kg, is the unit of analysis.

Across 2011–12 and 2013–14, 9,794 of the 10,907 adults aged 20+ in the grip files had usable combined results. The remaining 1,113 had no usable total. No missing readings were imputed. A home device, different technique, nonresponse or changes since those cycles may affect comparability.

For each of 12 age and sex groups (decades from 20 through 69, then 70+), use [pooled examination weights](https://wwwn.cdc.gov/nchs/nhanes/tutorials/weighting.aspx) of `WTMEC2YR / 2`. Each quartile cutoff is the first combined score at which the cumulative weight reaches 25%, 50% or 75%, including all ties. Equality moves into the higher band. The page shows actual participant counts and never interpolates an individual percentile. The 200-person floor is an engineering safeguard. It does not quantify precision. Review the complex survey design, uncertainty, nonresponse and effort flags before release.

## Push-ups and pull-ups

The [event scoring and recruit study](PUSH-PULL.md) answer different questions.

- **Marine Corps PFT.** Pick the applicable age band and scoring table. Enlisted recruits use the 17–20 band regardless of age. Combat arms Marines use the male table. Score the two-minute push-up and untimed pull-up options independently, including minimums and caps. Show ties and the next improvement. One event counts toward the PFT. This comparison cannot establish a complete test result.
- **Norwegian entrants.** Compare continuous push-ups in 2016 or overhand vertical pull-ups in 2020 with sex-specific quartiles. Participants were 17–29 across the study, mostly around age 19. A zero is an observed result. For women, zero vertical pull-ups matches both the first quartile and the median. Year-by-sex counts are unavailable, so the page avoids attaching study-wide denominators to those cutoffs. Selection and different protocols preclude generalizing these numbers to adults of every age.

## Military requirements

The [military calculator](ARCHITECTURE.md#military-fitness-comparison) checks one specific test per country against the selected table. It reuses an input only across matching protocols. A missing event stays unknown. A recorded zero participates in scoring. Each required group needs one qualifying alternative. Meeting all groups establishes only that the entered performances met the listed numerical thresholds. There is no estimated rank, age adjustment, sample size, probability of admission, medical assessment or official endorsement.

## Source and reuse review

- **Competition records.** OpenPowerlifting makes the data available under a [public-domain dedication](https://openpowerlifting.gitlab.io/opl-csv/introduction.html). Retain source, snapshot and attribution. The project’s code and website have separate terms.
- **U.S. survey.** The [NCHS agreement](https://www.cdc.gov/nchs/policy/data-user-agreement.html) limits use to statistical analysis and reporting. Publishing broad cutoffs and counts appears consistent with that purpose. Keep participant records private, never attempt identification and confirm the intended commercial model before monetization or redistribution. Follow [CDC attribution and nonendorsement guidance](https://www.cdc.gov/other/agencymaterials.html). CDC/NCHS data are available free of charge.
- **Repetitions.** Retain original descriptions of U.S. numerical rules. Credit Anders Aandstad, link the study and [CC BY 4.0](https://creativecommons.org/licenses/by/4.0/), and identify adaptations of Figure 4. The licence covers the published work. The individual records are restricted.
- **Five military tests.** Retain the source links, review dates, independent wording, Crown acknowledgements and Spanish BOE adaptation credit. The companion Gym Calculator `docs/MILITARY.md` records the basis for each use, including Brazilian official acts and New Zealand’s reproduction conditions. No permission is assumed for logos, official imagery, third-party material or full manuals.
- **UK limit.** Use three numerical requirements for one role only. No Open Government Licence or express MOD clearance was verified for Army Jobs. Review [MOD licensing guidance](https://www.gov.uk/government/publications/ministry-of-defence-copyright-and-merchandising-information-and-documents/ministry-of-defence-copyright-licensing-information) and confirm the factual-use assessment before commercial release. Seek clearance before broader extraction or reproduction.

These assessments describe the scope of the implementation. Recheck source changes, notices and terms at each refresh.
