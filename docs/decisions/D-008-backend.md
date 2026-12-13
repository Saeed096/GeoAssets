# D-008 — Backend: ASP.NET Core 10
Status: Accepted (approved by the user, 2026-12-13)
Date: 2026-12-13
Related: D-001 (whole stack); D-009, D-010; F-01, F-02, F-03, F-04, F-05, F-06, F-07, F-09, F-10, F-13, F-14

## Context
The backend holds:
- sign-in and roles (F-01, BR-1, BR-17, BR-18);
- user and category rules (F-02, F-03, BR-7, BR-8, BR-14 to BR-16);
- asset create, edit and soft delete with validation and photo upload (F-04 to F-06, BR-2, BR-9, BR-12, BR-13);
- the 10 m nearby check and the inside-Kingdom check (F-07, BR-3, BR-4);
- search and filters (F-09, BR-11), dashboard counts (F-10) and security logs (F-13).

It serves assumptions A-16 (staff accounts only), A-24 (browser only) and A-28 (one organization per copy). One developer builds it in 6–8 weeks (D-001 inputs).

## Options considered
### Option A — ASP.NET Core 10 + EF Core + Npgsql NetTopologySuite
- Pros:
  - **Support:** LTS until 2028-11-14 ([.NET support policy](https://dotnet.microsoft.com/platform/support/policy), checked 2026-12-13).
  - **Spatial queries:** EF translates `IsWithinDistance` to PostGIS `ST_DWithin`, and `geography` columns give metres ([Npgsql NTS](https://www.npgsql.org/efcore/mapping/nts.html), checked 2026-12-13).
  - **Security:** rate limiting is built in, for F-13 failed sign-ins ([ASP.NET Core rate limiting](https://learn.microsoft.com/en-us/aspnet/core/performance/rate-limit), checked 2026-12-13).
  - **Frontend fit:** Razor Pages renders the NDS markup directly (D-009).
  - **Skills:** in the user's skill set.
- Cons:
  - **Client platform:** a client standardized on Java would need a rewrite.
  - **NTS distances:** NetTopologySuite computes distances in .NET in degrees, so the distance must come from the database (see Consequences).
### Option B — Spring Boot 4 + Hibernate Spatial
- Pros:
  - **Support:** GA in 11/2025, runs on Java 25 LTS ([InfoQ](https://www.infoq.com/news/2025/11/spring-7-spring-boot-4); [Spring Boot requirements](https://docs.spring.io/spring-boot/4.0/system-requirements.html), checked 2026-12-13).
  - **Skills:** in the user's skill set.
  - **Security:** Spring Security is strong.
- Cons:
  - **Spatial queries:** calling `ST_DWithin` from JPQL needs a custom Hibernate `FunctionContributor` ([Hibernate forum](https://discourse.hibernate.org/t/hibernate-cant-detect-dwithin-query-on-springboot/9771), checked 2026-12-13).
  - **Image size:** a heavier container image (assumption, not measured).
### Option C — Django + GeoDjango (Python)
- Pros:
  - **Spatial features:** the most complete built-in spatial support (distance lookups, admin with maps). This is an assumption from general knowledge, not verified.
  - **Support:** 5.2 LTS until 04/2028 ([Django download](https://www.djangoproject.com/download/), checked 2026-12-13).
- Cons:
  - **Skills:** a new language for a single developer on a short timeline.
  - **Deployment:** native GDAL/GEOS dependencies make deployment heavier (assumption).
  - **Over-capacity:** we need only two spatial queries, so most of its spatial strength goes unused.

## Criteria and comparison (weights from D-001)
| Criterion (weight) | A ASP.NET Core | B Spring Boot | C Django | Why |
|---|---|---|---|---|
| C1 Fit, spatial (20) | 5 | 4 | 5 | A and C translate distance queries directly. B needs a custom function. |
| C2 Skills, speed (15) | 5 | 5 | 2 | Python is new to the team. |
| C3 Arabic / RTL (10) | 4 | 4 | 4 | All have resource-based localization. |
| C4 NDS fit (10) | 5 | 4 | 4 | Razor emits the prototype markup almost as is. Thymeleaf and Django templates also work. |
| C5 Maturity (10) | 5 | 5 | 4 | LTS to 2028 for A and C. Java 25 LTS for B. |
| C6 Accessibility (8) | 4 | 4 | 4 | Driven by the markup, not the framework. |
| C7 Licence, cost (8) | 5 | 5 | 5 | All open source and free. |
| C8 Security (7) | 5 | 5 | 5 | All mature. |
| C9 Deployment (6) | 5 | 4 | 4 | One small container for A. |
| C10 POC size (6) | 5 | 4 | 4 | A has the least configuration for this scope. |
| **Weighted score** | **4.82** | **4.40** | **4.05** | |

## Decision
Use ASP.NET Core 10 (LTS) with EF Core, the Npgsql provider and NetTopologySuite, as one web application that serves the pages (D-009) and the map data.

## Rationale (why it beats each alternative)
- **Against Spring Boot.** The two are close, and team skills are equal. The tie-breakers:
  - The spatial mapping to PostGIS is documented and works without custom code.
  - Razor Pages fits the server-rendered NDS frontend directly.
- **Against Django.** Django's spatial strength exceeds what we need (two queries). A new language puts the 6–8 week timeline at risk for one developer.

## Consequences
- **Trade-offs.**
  - The stack is tied to .NET; moving to Java later means rewriting the backend.
  - Spring's wider enterprise use in some government IT departments is not used (assumption).
- **Rule for phase 04.**
  - The nearby distance shown in F-07 must be computed in the database (`ST_Distance` on `geography`), never by NetTopologySuite in .NET, because NetTopologySuite works in degrees.
  - Saudi Arabia time for BR-13 comes from a fixed time-zone conversion, not from the server clock's zone.
- **Risks.**
  - In-memory rate limiting is per process. That is fine for one container, but needs revisiting if the app is scaled out.
- **Revisit if:**
  - the client mandates Java;
  - the team changes to Python or Java developers;
  - the app must scale to several instances (rate limiting, sessions).
