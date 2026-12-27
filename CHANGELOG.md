# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [5.0.1] - 2026-12-26

### Changed
- Migrated `MVFC.RazorRender.Playground.AppHost` from `Aspire.AppHost.Sdk/13.6.0` to `Microsoft.NET.Sdk` and added `Aspire.Hosting.Dotnet` package reference.
- Switched API registration in `AppHost.cs` from `AddProject<Projects.MVFC_RazorRender_Playground_Api>` to `AddDotnetProject` pointing to `../MVFC.RazorRender.Playground.Api/MVFC.RazorRender.Playground.Api.csproj`.
- Updated `ProjectAppHost` in `MVFC.RazorRender.Tests` to target `MVFC_RazorRender_Playground_AppHost` instead of `MVFC_RazorRender_Playground_Api`.
- Configured `RefitSettings` in `AppHostFixture` with `SystemTextJsonContentSerializer` using `JsonSerializerDefaults.Web`, camelCase `JsonStringEnumConverter`, and `DefaultJsonTypeInfoResolver` (with corresponding global usings added to `tests/MVFC.RazorRender.Tests/Usings.cs`).
- Updated central package dependencies in `Directory.Packages.props`:
  - Upgraded `Net10Version` from `10.0.14` to `10.0.16`.
  - Upgraded `AspireVersion` (`Aspire.Hosting.AppHost`, `Aspire.Hosting.Testing`, and new `Aspire.Hosting.Dotnet`) from `13.6.5` to `17.0.2`.
  - Upgraded `MessagePack` from `3.1.12` to `4.1.2`.
  - Upgraded `MVFC.Aspire.Helpers.Redis` from `11.0.0` to `15.1.0`.
  - Upgraded `MVFC.Pack.Analyzers` from `4.0.2` to `5.0.1`.
  - Upgraded `coverlet.collector` from `10.1.0` to `10.1.1`.
  - Upgraded `Microsoft.NET.Test.Sdk` from `18.12.0` to `18.13.0`.
  - Upgraded `xunit.runner.visualstudio` from `4.0.1` to `4.0.2`.
  - Upgraded `xunit.v3` from `4.0.3` to `4.0.4`.
  - Upgraded `Refit` from `16.4.0` to `18.2.1`.
  - Added `YamlDotNet` (`18.1.2`).

## [5.0.0] - 2026-11-12

### Added
- Support for .NET 11 (`net11.0`) target framework in `MVFC.RazorRender` (`net9.0;net10.0;net11.0`).
- Configured local .NET tools in `.config/dotnet-tools.json` (`dotnet-coverage` v18.12.0 and `dotnet-reportgenerator-globaltool` v5.3.11).
- Added comprehensive root `.editorconfig` enforcing C# and .NET coding conventions, Roslyn analyzers, and MVFC standards.
- Added `global.json` with SDK rollForward and prerelease support for .NET 11.

### Changed
- Migrated playground projects (`MVFC.RazorRender.Playground.Api` and `MVFC.RazorRender.Playground.AppHost`) and test project (`MVFC.RazorRender.Tests`) to target `net11.0`.
- Updated central package dependencies in `Directory.Packages.props`:
  - Upgraded `Aspire.Hosting.AppHost` and `Aspire.Hosting.Testing` to `13.6.5`.
  - Upgraded `MVFC.Aspire.Helpers.Redis` to `11.0.0`.
  - Upgraded `MVFC.Pack.Analyzers` to `4.0.2`.
  - Upgraded test tools (`Microsoft.NET.Test.Sdk` to `18.12.0`, `Microsoft.Testing.Platform` to `2.5.3`, and `xunit.v3` to `4.0.3`).
  - Upgraded `Refit` centrally to `16.4.0`.
  - Added centralized package versions for .NET 11 dependencies (`Microsoft.AspNetCore.Components.Web`, `Microsoft.Extensions.Caching.StackExchangeRedis`, `Microsoft.Extensions.Caching.Hybrid`, and `Microsoft.Extensions.Logging` to `11.0.0`).
- Updated `build.cake` to run pinned local tools (`dotnet tool restore` and `dotnet tool run`) instead of ad-hoc installations into `./tools`.
- Overhauled GitHub Actions CI/CD workflow (`ci.yml`):
  - Added multi-SDK setup for .NET 9, 10, and 11.
  - Standardized Cake and tool execution via `dotnet tool restore`.
  - Hardened publish pipeline with commit-to-main validation, OIDC token authentication, and release environment protections.
- Updated Refit interface generation in `AppHostFixture` from `RestService.For<T>` to `RestService.ForGenerated<T>`.
- Updated `Directory.Build.targets` condition to evaluate `'$(IsTestProject)' != 'true'` and removed redundant `CopyEditorConfigToSolutionRoot` target.
- Updated `README.md` and `README.pt-br.md` badges and documentation to reflect .NET 9, 10, and 11 support.

## [4.0.8] - 2026-10-31

### Added
- Enabled `<CentralPackageTransitivePinningEnabled>` in `Directory.Packages.props` for transitive package pinning.
- Configured `PrivateAssets` and `IncludeAssets` metadata for `coverlet.collector` in `MVFC.RazorRender.Tests`.

### Changed
- Upgraded `Aspire.AppHost.Sdk` in `MVFC.RazorRender.Playground.AppHost` from `13.5.3` to `13.6.0`.
- Updated central package dependencies in `Directory.Packages.props`:
  - Upgraded `Aspire.Hosting.AppHost` and `Aspire.Hosting.Testing` to `13.6.4`.
  - Upgraded `MVFC.Aspire.Helpers.Redis` to `10.1.1`.
  - Upgraded .NET 10 packages (`Microsoft.AspNetCore.Components.Web`, `Microsoft.Extensions.Caching.StackExchangeRedis`, and `Microsoft.Extensions.Logging` to `10.0.14`, and `Microsoft.Extensions.Caching.Hybrid` to `10.11.0`).
  - Upgraded test and tool dependencies (`Microsoft.NET.Test.Sdk` to `18.11.0`, `Microsoft.Testing.Platform` to `2.5.2`, `xunit.v3` to `4.0.2`, `xunit.runner.visualstudio` to `4.0.1`, `coverlet.collector` to `10.1.0`, `MessagePack` to `3.1.12`, and `MinVer` to `8.1.0-alpha.1`).
  - Explicitly pinned package versions for .NET 9 target framework dependencies.

## [4.0.7] - 2026-08-29

### Added
- Configured `<AspireUseCliBundle>true</AspireUseCliBundle>` in `MVFC.RazorRender.Playground.AppHost` to run DCP standalone, avoiding IDE-side 500 errors on F5 launch.
- Added `Microsoft.Testing.Platform` package reference to `MVFC.RazorRender.Tests`.

### Changed
- Upgraded `Aspire.AppHost.Sdk` in `MVFC.RazorRender.Playground.AppHost` from `13.1.1` to `13.5.3`.
- Updated central package dependencies in `Directory.Packages.props`, including `Aspire.Hosting` libraries to `13.5.3` and testing packages.
- Configured package reference properties for `xunit.runner.visualstudio` in the test project.
- Standardized file formatting and clean/coverage command runner options in `build.cake`.

## [4.0.6] - 2026-06-25

### Changed
- Updated NuGet package dependencies.

## [4.0.5] - 2026-04-08

### Fixed
- Bypassed `CopyEditorConfigToSolutionRoot` target locally to resolve `MSB3030` build errors.
- Delegated global styling rules to the internal `MVFC.Pack.Analyzers` package by deleting `.editorconfig` from root.
- Re-suppressed `MA0048` for `AppHost.cs` and `CA1707` for test projects using scoped `.editorconfig` files.
- Fixed CI rollback script by adding the missing `actions/checkout@v4` step to the `cleanup-tag-on-failure` job.

## [4.0.4] - 2026-04-08

### Changed
- Replaced `SonarAnalyzer.CSharp` with `MVFC.Pack.Analyzers` and addressed new code analysis rules.

## [4.0.3] - 2026-04-06

### Added
- Rollback mechanism to the CI pipeline for more resilient deployments.

### Changed
- Modernized the project icon.

## [4.0.2] - 2026-04-01

### Added
- Explicitly configured `LangVersion`, `AnalysisLevel`, and `AnalysisMode` settings in `Directory.Build.props` for stricter code analysis.

### Changed
- Refactored `DateTime` to `DateTimeOffset` in `.Mock` and `.Models` to comply with static analysis recommendations.
- Switched AppHost startup to use asynchronous `RunAsync()` instead of `Run()`.
- Renamed `Partial` folder and namespaces to `Partials` in the test project to follow naming conventions.

### Fixed
- Renamed `Directory.Build.target` to `Directory.Build.targets` to be correctly evaluated by MSBuild.
- Addressed SonarQube rule S1075 by removing hardcoded absolute URIs in `MockEntities.cs` and using `UriBuilder` instead.

## [4.0.1] - 2026-04-01

### Changed
- Improved code coverage reporting by explicitly excluding `tests` and `playground` projects in `codecov.yml` and `coverage.runsettings`.

## [4.0.0] - 2026-04-01

### Added
- Integrated **MinVer** for automatic Semantic Versioning based on Git tags.
- Configured `MinVerTagPrefix` as `v` to align with existing project tagging conventions.

### Changed
- Simplified GitHub Actions CI workflow by removing manual version extraction and project patching scripts.
- Optimized MSBuild property functions in `Directory.Build.Props` for more robust project categorization and exclusion (e.g., playground projects).

## [3.1.1] - 2026-03-21

### Changed
- CI/CD workflow refinements for automated publishing and coverage reporting
- Minor adjustments to Codecov configuration for status checks precision

## [3.1.0] - 2026/03/15

### Added

- `playground/` project: runnable ASP.NET Core application demonstrating real-world usage of the library
  - Welcome email endpoint (`GET /render/welcome`) — renders a Razor component to HTML, cached per email address
  - Invoice endpoint (`GET /render/invoice`) — renders an invoice component, cached per invoice number
  - Invoice as string endpoint (`GET /render/invoice/string`) — returns the rendered HTML as a JSON payload, suitable for email dispatch or PDF generation
  - AppHost project using [MVFC.Aspire.Helpers.Redis](https://github.com/Marcus-V-Freitas/MVFC.Aspire.Helpers) to provision Redis via Docker through .NET Aspire
- `AddRazorRenderCache` now accepts an optional `redisConnectionString` parameter
  - When provided, registers `IDistributedCache` via `StackExchange.Redis`, enabling `HybridCache` L2 layer automatically
  - When omitted, only L1 in-memory cache is used — no breaking change for existing callers
- Integration tests for the playground using `DistributedApplicationFactory` (Aspire testing pattern):
  - `ProjectAppHost` — bootstraps the AppHost for test runs
  - `AppHostFixture` — `IAsyncLifetime` fixture managing the test lifecycle
  - `AppHostTests` — end-to-end tests covering all render endpoints, cache hit behavior, and content assertions

### Changed

- `README.md` and `README.pt-BR.md` updated with:
  - New **Playground** section explaining motivation and how to run it
  - New cache configuration examples covering in-memory only and Redis L2
  - Explanation of the two-layer cache architecture (L1 memory / L2 Redis)

---

## [3.0.1] - 2026-03-14

### Changed

- Version adjustment to ensure correct release history.

---

## [3.0.0] - 2026-03-14

### Added

- Localized `README.md` files (English and Brazilian Portuguese) for the root and the main project.
- New `BlogView.razor` test view for better coverage of blog-like scenarios.

### Changed

- Updated GitHub Actions CI workflow to include more robust testing and coverage reporting.
- Improved `.editorconfig` for better code consistency.
- Refactored `RazorRenderTest.cs` to use the new `BlogView` for integration tests.

### Removed

- Deleted `.github/workflows/publish.yml` as part of the CI/CD consolidation.

---

## [2.0.1] - 2026-03-12

### Added

- Added GitHub Actions CI workflow for automated testing and coverage reporting
- Added Codecov integration for coverage tracking
- Added SonarAnalyzer.CSharp for static code analysis across projects
- Added `CONTRIBUTING.md` and updated `README.md` with NuGet badges and project links

## [2.0.0] - 2026-03-11

### Changed

- Translated all XML summary doc comments from Portuguese to English across all source files
- Rewrote `README.md` in English with expanded documentation (requirements, how it works, interfaces table, cache notes)
- Added `README.pt-br.md` with full Portuguese translation and cross-link to the English version

---

## [1.1.0] - 2025-11-16

### Added

- .NET 10 target framework support (`net10.0`) alongside `net9.0`
- Full project structure: services, interfaces, extension methods, DI registration
- Razor component rendering without cache (`RazorHtmlRenderService` / `IRazorHtmlRenderService`)
- Razor component rendering with hybrid cache (`CacheHtmlRenderService` / `ICacheRazorHtmlRenderService`)
- `AddRazorRender()` and `AddRazorRenderCache()` extension methods for DI setup
- `IRazorParameter` and `IRazorCacheParameter` strongly-typed parameter interfaces
- Test project with Razor view, mocks and integration tests

---

## [1.0.1] - 2025-11-12

### Fixed

- Corrected repository URL in package metadata

---

## [1.0.0] - 2025-11-12

### Added

- Initial release of `MVFC.RazorRender`
- Core project structure with Apache-2.0 license

---

[5.0.1]: https://github.com/Marcus-V-Freitas/MVFC.RazorRender/compare/v5.0.0...v5.0.1
[5.0.0]: https://github.com/Marcus-V-Freitas/MVFC.RazorRender/compare/v4.0.8...v5.0.0
[4.0.8]: https://github.com/Marcus-V-Freitas/MVFC.RazorRender/compare/v4.0.7...v4.0.8
[4.0.7]: https://github.com/Marcus-V-Freitas/MVFC.RazorRender/compare/v4.0.6...v4.0.7
[4.0.6]: https://github.com/Marcus-V-Freitas/MVFC.RazorRender/compare/v4.0.5...v4.0.6
[4.0.5]: https://github.com/Marcus-V-Freitas/MVFC.RazorRender/compare/v4.0.4...v4.0.5
[4.0.4]: https://github.com/Marcus-V-Freitas/MVFC.RazorRender/compare/v4.0.3...v4.0.4
[4.0.3]: https://github.com/Marcus-V-Freitas/MVFC.RazorRender/compare/v4.0.2...v4.0.3
[4.0.2]: https://github.com/Marcus-V-Freitas/MVFC.RazorRender/compare/v4.0.1...v4.0.2
[4.0.1]: https://github.com/Marcus-V-Freitas/MVFC.RazorRender/compare/v4.0.0...v4.0.1
[4.0.0]: https://github.com/Marcus-V-Freitas/MVFC.RazorRender/compare/v3.1.1...v4.0.0
[3.1.1]: https://github.com/Marcus-V-Freitas/MVFC.RazorRender/compare/v3.1.0...v3.1.1
[3.1.0]: https://github.com/Marcus-V-Freitas/MVFC.RazorRender/compare/v3.0.1...v3.1.0
[3.0.1]: https://github.com/Marcus-V-Freitas/MVFC.RazorRender/compare/v3.0.0...v3.0.1
[3.0.0]: https://github.com/Marcus-V-Freitas/MVFC.RazorRender/compare/v2.0.1...v3.0.0
[2.0.1]: https://github.com/Marcus-V-Freitas/MVFC.RazorRender/compare/v2.0.0...v2.0.1
[2.0.0]: https://github.com/Marcus-V-Freitas/MVFC.RazorRender/compare/v1.1.0...v2.0.0
[1.1.0]: https://github.com/Marcus-V-Freitas/MVFC.RazorRender/compare/v1.0.1...v1.1.0
[1.0.1]: https://github.com/Marcus-V-Freitas/MVFC.RazorRender/compare/v1.0.0...v1.0.1
[1.0.0]: https://github.com/Marcus-V-Freitas/MVFC.RazorRender/releases/tag/v1.0.0
