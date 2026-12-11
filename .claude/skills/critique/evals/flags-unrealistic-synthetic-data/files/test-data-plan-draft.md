# Draft — Synthetic data and performance test plan (for F-14)
Status: Draft

## 1. Data
Generate 10,000 assets with random latitude between 16.0 and 32.5 and random longitude between 34.0 and 56.0, spread evenly. Each asset gets a random category and status and an English name like "Asset 1234". No photos.

## 2. Measurement
Open the map page and the search page once each on the developer's laptop and record how long they take. Pass if both are "fast enough".

## 3. Scope
We test with exactly 10,000 assets because that is the target.
