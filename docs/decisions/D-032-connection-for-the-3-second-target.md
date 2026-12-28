# D-032 — The connection on which the 3-second target is measured
Status: Accepted (approved by the user, 2026-12-28)
Date: 2026-12-28
Related: D-031; F-14; T-05, T-20, T-21

## Context
F-14.AC-04 says that main pages open within 3 seconds. It does not name a connection. F-14.AC-07 asks us to document the one we use. T-05 showed that the connection decides the result. The same phone and the same page took:

| Connection | First opening of the map |
|---|---|
| Weak Wi-Fi (2.4 GHz, 34 % signal at the computer) | 6.2 s |
| Good Wi-Fi (5 GHz, 67 % signal at the computer) | **1.2 s** |
| Simulated on a computer: 1.8 / 3 / 10 Mbit/s | 6.5 / 4.3 / 2.0 s |

## Options considered
### Option A — Name no connection
- Pros: nothing to do.
- Cons: the same page can pass or fail on the day, and nobody can say who is right.
### Option B — Measure on a connection of at least 10 Mbit/s, and write down its speed
- Pros: a repeatable test with room to spare (about 2 s simulated). The client's criterion keeps its wording.
- Cons: users on slower connections wait longer, and the client must be told.
### Option C — Require 3 s on a slow connection too (about 2 Mbit/s)
- Pros: good for field staff with weak coverage.
- Cons: allows about 600 KB in total, and the map library alone is 336 KB. It needs another map design, which reopens D-011.

## Decision
Option B.

## Rationale
It makes the target testable without changing what the client approved. The client asked for no speed on weak connections, so the cost of Option C is not justified now.

## Consequences
- T-20 measures the speed of the connection before each series and records it with the results.
- T-21 states the condition in the demo notes, and checks the network of the demo room beforehand.
- If the client needs weak connections, that is a change request (CHG-xx).
