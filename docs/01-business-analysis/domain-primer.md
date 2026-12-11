# Domain Primer — Municipal / public-utility field asset inventory, Kingdom of Saudi Arabia
Last updated: 2026-12-11 (round 1)

> **Research note.** Research was done with a web search tool that returns summaries of the pages found; the primary legal texts were not read in full. Legal and regulatory points below are therefore **pointers for questions**, not legal conclusions. Anything that matters for scope is also raised as a question (Q-xx) and a default assumption (A-xx).

## Overview
The client is a body that manages public utilities (المرافق العامة) and wants to make an inventory (حصر) of its field assets: their data, geographic location and condition [client]. The examples given (street-light poles, trees, guidance signs) are typical **municipal** street assets [client]. In Saudi Arabia these are usually owned and run by municipalities and Amanahs under the Ministry of Municipalities and Housing (MOMAH, the ministry formerly abbreviated MOMRAH). For example, MOMAH publishes a yearly open-data set on "road lengths and lighting poles" on Balady [S-10]. Whether the client really is a government entity is not stated (→ G-01).

## How the business typically works
- **Asset management as a discipline.** ISO 55000:2024 sets out the vocabulary and principles. It frames asset management as managing assets over their whole life cycle, and it asks organizations to have adequate information on each asset's condition, performance, risks and costs [S-9]. A register of assets with location and condition, which is what the brief describes, is the information base for this. It is not the whole life cycle: planning, maintenance, renewal and disposal come on top of it (→ G-07).
- **Inventory first, then follow-up.** Saudi municipal programmes follow the same pattern:
  - MOMAH's unified road-management system covers a road inventory, technical condition assessment, periodic maintenance scheduling and work orders [S-11].
  - A MOMRAH mobile-mapping project built public-asset databases that combine asset images with geographic location, and gave each asset a digital identifier [S-12] (low-confidence: a contractor's project page).
  - In both, the inventory is the first step, and condition data is refreshed by inspection, not only at registration (→ G-06).
- **Field capture.** In such programmes, registering an asset means someone either goes to the asset or works from imagery, captures its position and a photo, and gives it an identifier [S-12] (low-confidence). Who does this, and with what permissions, is a key operating question (→ G-04).

## Key actors
| Actor | Role in this domain | Source |
|---|---|---|
| Municipality / Amanah, under MOMAH | Usual owner and operator of street lighting, trees and signage | [S-10], [S-11] |
| National Cybersecurity Authority (NCA) | Issues the Essential Cybersecurity Controls (ECC). These are mandatory for government entities. | [S-1], [S-2] |
| SDAIA / National Data Management Office (NDMO) | Regulates personal data under the PDPL, and government data management and classification | [S-3], [S-4], [S-8] |
| Communications, Space & Technology Commission (CST) | Cloud Computing Services Provisioning Regulations, including where government data may be held | [S-16], [S-17] |
| General Authority for Survey and Geospatial Information (GEOSA) | National geodetic reference frame (KSA-GRF17) and national geospatial standards | [S-5], [S-6], [S-7] |
| Digital Government Authority (DGA) | Regulatory framework for digital government, including accessibility guidance and digital identity (Nafath) | [S-13], [S-14], [S-15] |

## Regulation and standards (pointers, to confirm with the client)
- **Cybersecurity.** The current version of the NCA's ECC is ECC-2:2024. It applies to government ministries, authorities and establishments and their companies, and to operators of critical national infrastructure. Organizations in scope must comply with all applicable controls [S-1], [S-2]. If the client is a government entity, the system falls under ECC.
- **Data classification.**
  - NDMO standards classify government data into levels from Public up to Top Secret, based on the harm that disclosure would cause [S-8] (low-confidence: vendor summary; level names differ between sources).
  - The location and condition of public infrastructure may not be "Public" data. For example, an asset marked "out of service" could reveal weak points.
  - The classification level drives handling rules (→ G-08, G-17).
- **Personal data.**
  - The PDPL and its Implementing Regulations have been enforceable since 14 Sep 2024. Public entities register with SDAIA as controllers [S-3].
  - Draft amendments to the Implementing Regulations went to public consultation until 5 Nov 2026 [S-4], so details may change.
  - Personal data in this system is likely limited to the user accounts. Photos of assets in public places may also capture people or vehicles (→ G-08).
- **Where data is held.**
  - Under the CST Cloud Regulations, government entities' data must not be transferred outside the Kingdom except where Saudi law expressly allows it [S-17].
  - Government entities may only use service providers licensed or registered with CST [S-16], [S-17].
  - This is a business/regulatory constraint for Design; it is recorded here only as a constraint.
- **Geographic reference.**
  - GEOSA maintains KSA-GRF17, the national geodetic reference frame [S-5], [S-7].
  - GEOSA also publishes a national overview of the geospatial standards that matter for interoperability [S-6].
  - If asset locations must be exchanged with other government bodies, they may expect these references (→ G-18).
- **Digital government.**
  - The DGA's regulatory framework covers digital government principles, policies and standards [S-14].
  - Government entities are reported to be held to WCAG 2.1 AA accessibility [S-13] (low-confidence: sources disagree on the version).
  - Nafath is the national digital identity / single sign-on for government services [S-15].
  - Whether these apply to an internal staff-only system is unclear (→ G-16, G-26).

## Common risks and failure points
- **Duplicates and identity.** If assets have no stable identifier, the same asset gets registered twice. The brief already anticipates this with its nearby-assets check [client]. Industry programmes give every asset a digital identifier [S-12] (low-confidence).
- **Stale condition.** A register whose condition is set only at registration quickly stops reflecting reality. Inventory programmes pair it with periodic assessment [S-11].
- **Scope creep from register to maintenance.** Condition tracking naturally pulls in maintenance scheduling and work orders [S-11]. A "simple" system needs an explicit boundary (→ G-07).
- **Over-sharing of infrastructure data.** This is a classification issue [S-8] (low-confidence).

## What this means for our client
The brief describes a clean **register + map + counts**. Research suggests five things to clarify:
1. Who the entity is, and therefore which obligations apply (G-01, G-08).
2. How condition is kept current over time (G-06).
3. Where the boundary with maintenance management lies (G-07).
4. Who actually goes to the field to register assets (G-04).
5. How sensitive the asset locations are and who may see them (G-17).

## Sources
| ID | Title | Publisher | URL | Accessed | Reliability |
|---|---|---|---|---|---|
| S-1 | Essential Cybersecurity Controls (ECC-2:2024) — controls list | National Cybersecurity Authority | https://nca.gov.sa/en/regulatory-documents/controls-list/ecc/ | 2026-12-11 | High — regulator (via search summary) |
| S-2 | Saudi Arabia's Essential Cybersecurity Controls 2024 (ECC-2): Key Updates | Clyde & Co | https://www.clydeco.com/en/insights/2025/01/saudi-arabia-essential-cybersecurity-controls | 2026-12-11 | Medium — law firm |
| S-3 | Expert guide to data protection and cyber security laws — Saudi Arabia | CMS | https://cms.law/en/int/expert-guides/cms-expert-guide-to-data-protection-and-cyber-security-laws/saudi-arabia | 2026-12-11 | Medium — law firm |
| S-4 | SDAIA publishes draft amendments to the Implementing Regulations of the PDPL | Clyde & Co | https://www.clydeco.com/en/insights/2026/10/sdaia-publishes-draft-amendments-to-the-pdpl | 2026-12-11 | Medium — law firm, Oct 2026 |
| S-5 | Geodesy (KSA-GRF17) | GEOSA | https://www.geosa.gov.sa/en/About/Pages/Geodesy.aspx | 2026-12-11 | High — national authority |
| S-6 | KSA Geospatial Standards | GEOSA | https://geosa.gov.sa/en/products/Pages/KSAGeospatialStandards.aspx | 2026-12-11 | High — national authority |
| S-7 | EPSG:9333 — KSA-GRF17 (2D) | epsg.io | https://epsg.io/9333 | 2026-12-11 | Medium — registry mirror |
| S-8 | Understanding the Saudi NDMO Standards | Fortra | https://www.fortra.com/blog/understanding-NDMO-standards | 2026-12-11 | Low — vendor blog |
| S-9 | ISO 55000:2024 Asset management — Vocabulary, overview and principles | ISO | https://www.iso.org/standard/83053.html | 2026-12-11 | High — standards body |
| S-10 | Open data (incl. "Road Lengths and Lighting Poles") | Balady / MOMAH | https://www.balady.gov.sa/en/open-data | 2026-12-11 | High — ministry |
| S-11 | Ministry develops unified system for road management and maintenance | Balady / MOMAH | https://www.balady.gov.sa/en/news/ministry-municipalities-and-housing-develops-unified-system-road-management-and-maintenance | 2026-12-11 | High — ministry |
| S-12 | Our Projects (MOMRAH mobile mapping of public assets) | Contractor website (gt.com.sa) | https://gt.com.sa/?p=535 | 2026-12-11 | Low — marketing page |
| S-13 | Saudi Arabia's accessibility laws | Deque | https://www.deque.com/accessibility-compliance/mena/saudi-arabia/ | 2026-12-11 | Low — vendor; version conflicts with other sources |
| S-14 | Digital Government Regulatory Framework | Saudipedia | https://saudipedia.com/en/digital-government-regulatory-framework | 2026-12-11 | Medium — national encyclopedia |
| S-15 | Nafath App (case study) | OECD OPSI | https://oecd-opsi.org/wp-content/uploads/2024/01/Nafath-App-1-2024-1.pdf | 2026-12-11 | Medium — OECD, Jan 2024 |
| S-16 | Cloud Computing Services Provisioning Regulations | CST | https://cst.gov.sa/en/RulesandSystems/RegulatoryDocuments/Pages/CCRF.aspx | 2026-12-11 | High — regulator (page body not captured) |
| S-17 | Data localization and regulation of non-personal data — Saudi Arabia | Baker McKenzie | https://resourcehub.bakermckenzie.com/en/resources/global-data-and-cyber-handbook/emea/saudi-arabia/topics/data-localization-and-regulation-of-non-personal-data | 2026-12-11 | Medium — law firm |
