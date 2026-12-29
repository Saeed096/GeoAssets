# D-034 — How an uploaded photo is re-encoded
Status: Accepted (the user chose option A, 2026-12-29)
Date: 2026-12-29
Related: D-001, D-008, D-012; F-04, F-05, F-13; BR-9; T-12, T-14

## Context
D-012 says that an uploaded photo is "re-encoded or stripped of metadata" before it is stored, and leaves the choice to the task. T-12 plans re-encoding: the server opens the picture and writes a new file from its pixels, so hidden content and the place where the photo was taken do not reach the store.

.NET has no picture encoder that works on Linux, where the app runs (D-016, Docker). Re-encoding therefore needs a new package. Each package below was checked on nuget.org on 2026-12-29.

## Options considered
### Option A — SkiaSharp 4.159.0, with `SkiaSharp.NativeAssets.Linux.NoDependencies`
- Pros:
  - MIT licence: free for any organisation.
  - Reads and writes JPG and PNG, applies the rotation that phones store beside the picture, and has a build for .NET 10.
  - The Linux package needs no extra system libraries, so the Docker image keeps its base.
- Cons:
  - Contains native code (Google's Skia), so security updates of the package must be followed.
  - The app image grows. The Linux package is a 58 MB download for all processor types; only a part of it is used.
### Option B — ImageSharp 4.1.4
- Pros: all .NET code, small (1.4 MB), no native code.
- Cons: the Six Labors Split License. It is free for open source, non-profit bodies and companies under 1 million USD a year. All others need a paid licence. Whether this project, for a government client, is free is a legal question that nobody has answered.
### Option C — Magick.NET 15.1.2
- Pros: Apache 2.0 licence. Reads more than 100 formats.
- Cons: the largest (102 MB download). Its strength, many formats, is not needed and means more native code that reads untrusted files.
### Option D — No package: remove the metadata from the file with our own code
- Pros: no dependency. The picture keeps its exact quality. D-012 allows it.
- Cons: we write and maintain code that reads two binary formats from untrusted files. The pixels are never opened, so a damaged file or one with hidden data inside the picture is stored. The rotation of phone photos must be kept by hand.

## Decision
Option A.

## Rationale
- It is the smallest choice that really re-encodes and has no open licence question.
- Option B has the best technical fit, but its licence would need a purchase or a legal answer from the client.
- Option C brings more code than two formats need.
- Option D saves a package, but it gives weaker protection and more code of our own in the most exposed place.

## Consequences
- Two packages are added to `GeoAssets.Web.csproj`. Only one class uses them, so they can be replaced later.
- A photo keeps its type (JPG stays JPG, PNG stays PNG) and its size in pixels. JPG is written with quality 90, which the eye does not notice.
- Opening a picture needs memory for every pixel, so a small file with an enormous picture could exhaust the server. Photos above 50 megapixels are refused.
- T-19 checks the packages for known security problems.
- **Revisit if:** the package is no longer maintained, or other formats such as HEIC are approved.
