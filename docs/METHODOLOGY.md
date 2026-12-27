# How RankMyLift calculates your percentile

## What does your percentile mean?

RankMyLift compares your individual lifts or Wilks/DOTS scores with powerlifting competition results from [OpenPowerlifting](https://www.openpowerlifting.org/). Your percentile is the percentage of eligible results in your comparison group that are equal to or below your result.

For example, if 750 of the 1,000 eligible bench press results in your group are equal to or below your bench press, your result is the 75th percentile. Tied results receive the same percentile.

## How much do I need to lift to reach a target percentile?

For a bench press, squat or deadlift, choose a percentile from 1 to 100. We find the lightest recorded lift in your comparison group that reaches your goal, then round up to a multiple of 2.5 kg or 5 lb. If the weight is already an exact multiple, it stays the same.

For example, if the 75th percentile starts at 150 kg, the target in kilograms is 150 kg. That converts to 330.693 lb, so 330 lb falls short and the target in pounds is 335 lb. The chart shows the percentile at the rounded weight.

Your unrounded percentile determines whether you have already reached the goal. Otherwise, the calculator shows the difference between your lift and the target weight.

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
