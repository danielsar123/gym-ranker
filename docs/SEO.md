# Search strategy and evaluation

## Audience and evidence

A visitor should be able to identify the test, choose the right reference and leave with a comparison they can repeat. Keep the established powerlifting calculator at the root. Link to tools with different purposes through the navigation, related tools and methodology.

The December 2026 review sampled public results for fitness and strength percentile calculators, individual lifts by age and bodyweight, grip by age and sex, and repetition norms. The linked pages establish competing features. These are hypotheses about what visitors want. Search Console query history and verified search volumes were unavailable, so there is no numeric traffic or position forecast.

The [public homepage](https://rankmylift.com/) supported both scores and individual lifts. At review time the [public sitemap](https://rankmylift.com/sitemap.xml) listed the root, methodology and privacy pages. The local sitemap now contains eleven URLs, including three lift guides and a separate one-rep max calculator. These counts describe what the sitemaps advertise. Index coverage must be verified separately.

[HowFitAmI](https://howfitami.app/en/fitness-check/) offers multiple age-based comparisons. A single overall fitness percentile here would mix people and protocols that were never sampled together. The homepage explains how to choose a comparison, with direct links to the relevant measures. This follows [Google's guidance on useful original content](https://developers.google.com/search/docs/fundamentals/creating-helpful-content).

## Search intent and page decisions

| Public route | Likely question and evidence | What the page offers |
| --- | --- | --- |
| `/` | “How strong am I?” and “What percentile is my DOTS or Wilks score?” [Fitness Volt](https://fitnessvolt.com/powerlifting/calculators/percentile/) compares competition outcomes. [Strength Level](https://strengthlevel.com/dots-calculator) calculates DOTS points from a total. | Rank an existing score among eligible meet results. Explain what counts as a tie, why scores and lifts differ, and where to find population comparisons. |
| `/bench-press-percentile-calculator` | “What percentile is a 225 lb bench?” [Stronger](https://www.strongermobileapp.com/tools/bench-press-calculator) includes an estimated maximum and best-lifter comparisons. | Rank an actual single, explain the pause and show examples for 135 and 225 lb. Identify the number of meet results, including repeat lifters. |
| `/squat-percentile-calculator` | “How good is a 315 lb squat at my weight?” [Wheytlifting](https://wheytlifting.com/strength-standards/squat/) organizes standards by weight, sex and age. | Show depth and equipment guidance, 225 and 315 lb examples and target loads by weight class. |
| `/deadlift-percentile-calculator` | “Where does a 405 lb deadlift rank?” [RIRLift](https://www.rirlift.com/tools/deadlift-standards/) includes weight-class comparisons. | Explain stance coverage. Show 315 and 405 lb examples, sample counts and independently rounded kg and lb targets. |
| `/one-rep-max-calculator` | “What is my 1RM from five reps?” and “How many reps could I lift at another weight?” See the [research and assumptions](METHODOLOGY.md#one-rep-max-and-rep-chart). | Serve an example chart in the initial HTML. Estimate one lift from a set, show the formula and keep calculated maxes separate from percentile rankings. |
| `/grip-strength` | “What is a typical grip strength for my age and sex?” [Outscore](https://outscoreathletics.com/norms/grip-strength-by-age) already covers age-specific norms. See [survey methods](US-FITNESS.md). | Explain combined versus single-hand readings before entry. Let readers use both survey tables without submitting. Show counts and the measurement years. |
| `/push-up-pull-up-calculator` | “Which PFT event earns more points at my age?” [USMilitary.app](https://usmilitary.app/marine-pft-calculator/) covers full-test scoring. | Compare the two alternatives by age and scoring table. Explain caps, exact ties and the next score increase. Keep the timed protocol visible. |
| `/push-up-pull-up-calculator/recruits` | “How many pull-ups or continuous push-ups are typical?” [Strength Level push-ups](https://strengthlevel.com/strength-standards/push-ups) and [pull-ups](https://strengthlevel.com/strength-standards/pull-ups) cover lifters by age and sex. | Show measured quartiles, including zero, from a specific young recruit population. Explain why this evidence cannot answer the broader adult-by-age question. |
| `/military-fitness-calculator` | “Which military fitness tests could I pass?” [AthleteCalcs](https://athletecalcs.com/military/military-fitness-comparison/) compares U.S. branches. [Project Selection](https://projectselection.co.uk/assessment/) covers a UK event. | Compare five named tests and show exact gaps or missing events. Keep distinct distances and movement protocols separate. State the limits of a fitness-only check. |

Prioritize individual lifts and grip first because the app can answer specific questions with measured data. The lift tables use one labeled adult cohort (ages 30–34, raw, tested) to make the full set of weight classes readable on phones and limit the data loaded on first request. This is an illustrative choice, with no claim that the age range is typical or popular. The calculator supports other groups. The public examples answer conditional questions about meet results, never the percentage of all adults who can perform a lift. See the [competition rules](https://www.powerlifting.sport/rules/codes/info/technical-rules) for one federation's technique requirements.

Assess whether the two distinct repetition pages answer different needs. Test interest in international comparisons before adding roles. Keep target selection inside the lifting result and retain `/methodology` and `/privacy` as independent reference pages.

## Indexing and performance

- Serve useful headings, explanatory text, tables and links in HTML. Give each public page one canonical URL, a unique title and description and social preview metadata. Keep demographic and unit variants on the same page. Follow [Search Essentials](https://developers.google.com/search/docs/essentials).
- The nine calculator pages describe a free WebApplication in JSON-LD. This is descriptive markup. [Google’s software app guidance](https://developers.google.com/search/docs/appearance/structured-data/software-app) also calls for a review or rating for rich result eligibility. Do not invent reviews or mark up hidden content.
- Keep the eleven canonical URLs in the sitemap. Allow crawlers to read the [noindex directive](https://developers.google.com/search/docs/crawling-indexing/block-indexing) on result and invalid-input pages. Omit these from the sitemap, social cards and structured data. The copied training note contains plain text, so sharing never requires publishing a personalized URL.
- Both HTTPS host variants returned a homepage with the bare-domain canonical in the public audit. For known public paths the app now returns one 308 redirect to resolve www, case and trailing slash variants. The homepage aliases also lead to the root. Query parameters survive redirects. No host redirect applies to personal results, POSTs, localhost or unknown hosts. Check both hosts after release in case an upstream rule intervenes. See [canonical URL guidance](https://developers.google.com/search/docs/crawling-indexing/consolidate-duplicate-urls).
- Use [descriptive titles](https://developers.google.com/search/docs/appearance/title-link) consistent with the visible page. Link the lift pages from the root, methodology and one another through [crawlable links](https://developers.google.com/search/docs/crawling-indexing/links-crawlable). The [breadcrumb markup](https://developers.google.com/search/docs/appearance/structured-data/breadcrumb) mirrors the visible route from Powerlifting to each lift. Use a stable [favicon URL](https://developers.google.com/search/docs/appearance/favicon-in-search).
- Load page-specific assets where needed. Preload the gym background only on public pages that use it so the browser can [discover the image before CSS parsing](https://web.dev/articles/optimize-lcp). Keep the local SVG plot on lift results and defer interactive scripts. Monitor actual loading, responsiveness and layout stability separately from local lookup speed.

## Verification

1. On localhost, map the sitemap host to the local origin. Check that both GET and HEAD reach a 200 response for each public URL, including after an alias redirect. Check canonical equality, unique titles and descriptions, internal paths, anchors and asset references. Parse JSON-LD for the nine calculator pages and three breadcrumb lists and match the entity URLs to their canonicals.
2. Test valid, blank and malformed submissions, an expired token and a sparse lift. Confirm `noindex, follow`, `no-store` and absence of canonical, social and application metadata on personal responses.
3. Check narrow screens and keyboard controls. Confirm reference content is accessible before interaction. Review card images and the readable first screen. Local checks cannot verify production crawling, Search Console status or field performance.

## Measurement

Use the [Search Console performance report](https://support.google.com/webmasters/answer/7576553?hl=en) to track impressions, clicks, click-through rate and average position. The goal is more nonbranded clicks and a lower position number for the same searches. Compare two complete 28-day windows after indexing with the earlier site baseline. Check seasonality and whether new pages displace existing traffic.

1. Before release, save the last complete 28 days of Web search performance. Exclude branded terms such as “rankmylift” and “rank my lift”. Keep a fixed group of queries with impressions, broken out by device and country. Track new queries separately. Google reports the [average position of the highest result](https://support.google.com/webmasters/answer/7042828?hl=en) across impressions. Newly visible queries at lower ranks can worsen the average even as clicks grow.
2. Use the query patterns below in separate Search Console filters. Review the Pages tab to see which page Google returns. Measure the whole site for each query before attributing gains to a page. Count how many baseline terms move into the top ten and top three and check whether those terms earn more clicks.
3. After the owner releases the changes, verify that the sitemap can be read and inspect representative URLs for indexing and selected canonicals. Compare complete windows once indexed. Check mobile and desktop separately. With sparse impressions, extend the window before drawing conclusions.
4. Investigate high-impression terms in positions 4–20 first. If the right page appears but gets few clicks, compare the visible title and snippet against the question. If the home and lift pages exchange places without a net gain, review intent and links before adding pages. If impressions are missing, check discovery and indexing before rewriting copy.

### Suggested query filters

- **General comparisons and scores**  `(?i)(fitness percentile|strength percentile|how strong am i|dots percentile|wilks percentile)`
- **Lifts and milestones**  `(?i)(bench( press)?|deadlift|squat).*(percentile|standard|by age|by weight)|(225.*bench|315.*squat|405.*deadlift)`
- **Max estimates**  `(?i)(1[ -]?rm|one[ -]?rep[ -]?max|rep max calculator|rep max chart)`
- **Grip**  `(?i)(grip strength|handgrip|grip percentile)`
- **Repetition benchmarks**  `(?i)(push[ -]?ups?|pull[ -]?ups?).*(percentile|median|average|standard)`

### Interpreting calculator use

If existing aggregate diagnostics support it, compare successful calculations and validation errors to page requests. A table reader can get an answer without submitting. Multiple clicks or submissions cannot establish unique users or return rates. Use follow-up usability sessions to test whether people understand their reference and can repeat the measurement. Avoid recording scores, query strings, clipboard contents or tracking identifiers.
