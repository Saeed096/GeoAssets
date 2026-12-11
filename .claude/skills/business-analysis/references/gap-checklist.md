# Gap checklist

Walk through every area. For each, ask: *Is this stated? Is it consistent? Is it assumed without being said?* Not every area applies to every business; skip with a reason, don't skip silently.

## Gap types
- **Missing** — something the business needs that the brief doesn't mention.
- **Contradiction** — two statements in the brief (or brief vs. research) that can't both be true.
- **Hidden assumption** — something the brief takes for granted ("users will upload their data", "we already have the data").
- **Ambiguity** — a statement that can be read in more than one way ("real time", "all assets", "the manager approves").
- **Risk** — something stated that is likely to go wrong (regulatory, volume, dependency, timeline).

## Areas
1. **Purpose & outcomes** — What problem is solved? For whom? How will success be measured (numbers, dates)? What happens if nothing is done?
2. **Scope** — What is in, what is explicitly out? Is this POC scope the same as the long-term vision? What must the POC prove?
3. **Stakeholders & roles** — Who uses it, who pays, who approves, who is affected but not consulted? Are roles and permissions described?
4. **Core entities** — What are the main "things" (assets, orders, sites, customers…)? Their lifecycle: created, changed, retired by whom and when?
5. **Processes** — Step by step for the main flows. Who triggers each step? What are the exceptions, rejections, reversals, edge cases?
6. **Business rules** — Calculations, thresholds, approvals, deadlines. Are they precise enough to implement (numbers, units, rounding)?
7. **Data** — Where does it come from today? Quality, ownership, volume, history to migrate? Who is the source of truth?
8. **Location & geography** — Regions, sites, time zones, languages, currencies, units of measure, maps/coordinates if relevant.
9. **Volumes & timing** — How many users, records, transactions? Peaks and seasonality? Expected growth?
10. **Regulation & compliance** — Applicable laws, licenses, audits, retention, privacy of personal data. Compare against the domain primer.
11. **Integration with the outside world** — Other organizations, partners, existing processes or documents (business level: *who* exchanges *what*, not *how*).
12. **Reporting & decisions** — What decisions will people make with this? Which reports, how often, for whom?
13. **Current state** — How is it done today? What's wrong with it? What must be kept?
14. **Constraints** — Budget, deadline, people, policy, stated preferences (record stated technologies as constraints and ask the business reason).
15. **Risks & dependencies** — What has to be true for this to work? Who outside the team must deliver something?
16. **Terminology** — Words used inconsistently or with a domain-specific meaning.

## Recording a gap
Each gap in `gap-register.md` has: ID, type, area, description, evidence (quote from brief with source file, or `[S-n]`), impact (High/Medium/Low), and the Q-xx and/or A-xx it leads to. A gap with no question and no assumption is not finished.
