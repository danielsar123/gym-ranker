# Search strategy and evaluation

## Audience and evidence

A visitor should be able to identify the test, choose the right reference and leave with a comparison they can repeat. Keep the established powerlifting calculator at the root. Link to tools with different purposes through the navigation, related tools and methodology.

The following hypotheses come from a qualitative review of public results and competing calculators in December 2026. The linked pages establish what already exists. No verified keyword volumes, analytics baseline or ranking forecast informed these priorities.

| Public route | Likely question and evidence | What the page offers |
| --- | --- | --- |
| `/` | “What percentile is my bench press?” and “How much for the top 25%?” [Fitness Volt](https://fitnessvolt.com/powerlifting/calculators/percentile/) and [LiftGauge](https://liftgauge.com/strength-standards/powerlifting-total) illustrate the market for competition and total comparisons. | Keep the form first. Show the metric denominator, tied results and a loadable target in the same cohort. Include squat, deadlift, Wilks and DOTS without duplicating the calculator by lift. |
| `/grip-strength` | “What is a typical grip strength for my age and sex?” [Outscore](https://outscoreathletics.com/norms/grip-strength-by-age) and [other grip tools](US-FITNESS.md) show demand for interpretable norms is plausible. | Explain combined versus single-hand readings before entry. Let readers use both survey tables without submitting. Show counts and the measurement years. |
| `/push-up-pull-up-calculator` | “Which PFT event earns more points at my age?” [USMilitary.app](https://usmilitary.app/marine-pft-calculator/) covers full-test scoring. | Compare the two alternatives by age and scoring table. Explain caps, exact ties and the next score increase. Keep the timed protocol visible. |
| `/push-up-pull-up-calculator/recruits` | “How many pull-ups or continuous push-ups are typical?” [Strength Level push-ups](https://strengthlevel.com/strength-standards/push-ups) and [pull-ups](https://strengthlevel.com/strength-standards/pull-ups) cover lifters by age and sex. | Show measured quartiles, including zero, from a specific young recruit population. Explain why this evidence cannot answer the broader adult-by-age question. |
| `/military-fitness-calculator` | “Which military fitness tests could I pass?” [AthleteCalcs](https://athletecalcs.com/military/military-fitness-comparison/) compares U.S. branches. [Project Selection](https://projectselection.co.uk/assessment/) covers a UK event. | Compare five named tests and show exact gaps or missing events. Keep distinct distances and movement protocols separate. State the limits of a fitness-only check. |

Prioritize existing lift searches and grip comparison queries first. Assess whether the two distinct repetition pages answer different needs. Test interest in international comparisons before adding roles. Keep target selection inside the lifting result and retain `/methodology` and `/privacy` as independent reference pages.

## Indexing and performance

- Serve useful headings, explanatory text, tables and links in HTML. Give each public page one canonical URL, a unique title and description and social preview metadata. Keep demographic and unit variants on the same page. Follow [Search Essentials](https://developers.google.com/search/docs/essentials).
- The five tools describe a free WebApplication in JSON-LD. This is descriptive markup. [Google’s software app guidance](https://developers.google.com/search/docs/appearance/structured-data/software-app) also calls for a review or rating for rich result eligibility. Do not invent reviews or mark up hidden content.
- Keep the seven canonical URLs in the sitemap. Allow crawlers to read the [noindex directive](https://developers.google.com/search/docs/crawling-indexing/block-indexing) on result and invalid-input pages. Omit these from the sitemap, social cards and structured data. The copied training note contains plain text, so sharing never requires publishing a personalized URL.
- Load page-specific assets where needed. Keep the local SVG plot on lift results and defer interactive scripts. Monitor actual loading, responsiveness and layout stability separately from local lookup speed.

## Verification

1. On localhost, map the sitemap host to the local origin. Check HTTP success, canonical equality, unique titles and descriptions, internal paths, anchors and asset references. Parse JSON-LD for the five calculators and match the entity URLs to their canonicals.
2. Test valid, blank and malformed submissions, an expired token and a sparse lift. Confirm `noindex, follow`, `no-store` and absence of canonical, social and application metadata on personal responses.
3. Check narrow screens and keyboard controls. Confirm reference content is accessible before interaction. Review card images and the readable first screen. Local checks cannot verify production crawling, Search Console status or field performance.

## Measurement

After an owner-led release, use [Search Console](https://support.google.com/webmasters/answer/7576553?hl=en) to verify indexing and selected canonicals. Compare two complete 28-day windows after indexing, with a matched earlier site baseline. Separate branded searches, tool and protocol queries, device and country. Track impressions, clicks, click-through rate and position. Check sitewide nonbrand clicks and existing lifting pages for displacement, seasonality and ranking changes.

If existing aggregate diagnostics support it, compare successful calculations and validation errors to page requests. A table reader can get an answer without submitting. Multiple clicks or submissions cannot establish unique users or return rates. Use follow-up usability sessions to test whether people understand their reference and can repeat the measurement. Avoid recording scores, query strings, clipboard contents or tracking identifiers.
