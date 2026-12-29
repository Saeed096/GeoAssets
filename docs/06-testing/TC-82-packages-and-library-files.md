# TC-82 — Packages and library files have no known vulnerability
Criteria: F-13.AC-06 (partial) · Task: T-19 · Kind: Manual
Languages / devices: not device-dependent

Partial: this checks the code of others that reads the input. Our own checks are in TC-79. Run it again before a release: the answer changes with time.

## Steps and expected result
1. `dotnet list package --vulnerable --include-transitive` and `--deprecated`: nothing.
2. SkiaSharp (D-034): the version is outside every published advisory.
3. The npm packages behind `wwwroot/lib/map`: `npm audit` finds nothing, and the files are the published ones.
4. NDS: no security fix after our commit that touches a file we ship.
5. The .NET runtime in the image is the current 10.0 version.

## Results
| Date | Build / commit | Result | Bug |
|---|---|---|---|
| 2026-12-29 | cf2df09 · details below | Pass | — |

| Item | Ours | Found |
|---|---|---|
| NuGet, both projects, with transitive packages | — | 0 vulnerable, 0 deprecated. Newer versions exist only on the 11.x line, which needs .NET 11 (D-008) |
| SkiaSharp and its Linux package | 4.159.0 (latest) | One advisory, GHSA-j7hp-h8jx-5ppr, for versions before 2.88.6 |
| maplibre-gl | 6.23.1 (latest) | One advisory, GHSA-jrc7-96c5-q579, for 6.0.0 to 6.4.0 and before 5.24.1 |
| pmtiles, @protomaps/basemaps | 4.5.0, 5.7.2 (latest) | None |
| The five map files | — | Equal to the published packages, without the `sourceMappingURL` line |
| NDS | 779e1b2 | 245 newer commits. By their titles, one is a security fix: f4de8b02 in the text editor, which is not among the three files we ship |
| .NET runtime in the image | 10.0.16 | The version of the current 10.0 packages |

Not checked: the system packages inside the container images. That needs an image scanner, which sends the package list to an outside service.
