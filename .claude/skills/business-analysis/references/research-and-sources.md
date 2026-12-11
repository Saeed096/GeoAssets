# Domain research and sources

## Why
Clients describe their business from the inside and leave out what is "obvious" to them. Research tells us what is normal in the domain — actors, regulations, typical processes, common failure points — so we can ask about what the client didn't mention. It does not replace the client: where the domain and the client differ, the client's reality wins, but we ask about the difference.

## How to research
1. From the brief, list the domain(s), the country/region, and the key activities.
2. Use the available web search / fetch tools. Search for, in this order:
   - Regulations, licensing, compliance and standards that apply in that region.
   - How the core process typically works (value chain, lifecycle of the main "thing" the business manages).
   - Key actors and roles (internal and external: regulators, partners, customers, suppliers).
   - Industry terminology (for `glossary.md`).
   - Common problems, risks and failure cases in the domain.
   - Typical volumes, seasonality or benchmarks, if relevant.
3. Prefer 5–15 good sources over many weak ones. Stop when new searches only repeat what you have.
4. If no web tool is available, say so to the user, write the primer from general knowledge, and mark **every** claim as an assumption (A-xx). Do not invent citations.

## Source register
At the end of `domain-primer.md`, keep a source list. Cite in text as `[S-1]`.

```markdown
## Sources
| ID | Title | Publisher | URL | Accessed | Reliability |
|---|---|---|---|---|---|
| S-1 | ... | ... | https://... | YYYY-MM-DD | High — national regulator |
```

## Reliability rating
| Rating | Typical sources |
|---|---|
| High | Laws and regulators, government statistics, standards bodies (ISO etc.), official industry associations, peer-reviewed research |
| Medium | Reputable trade press, established consultancies, vendor documentation describing the domain (not their product) |
| Low | Blogs, forums, marketing pages, undated or anonymous content |

- A claim that rests only on **Low** sources is labeled `(low-confidence)` and should also become an assumption if anything depends on it.
- Note the region of each source. A regulation from another country is not evidence for this client's country.
- Note the date. Regulations change; flag sources older than ~3 years for anything legal.

## Rules
- Every factual domain statement in the primer has at least one `[S-n]`.
- Copy facts, not text: summarize in your own words, short quotes only.
- Do not cite a page you did not actually open.
- Research never fills a client gap silently. If research suggests the answer, it becomes a question ("Is it true for you that…?") plus a default assumption.
