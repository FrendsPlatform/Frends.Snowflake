# Changelog

## [1.3.0] - 2026-12-14

### Changed

- Added support for .NET 10.
- Update dependencies versions to the latest versions supporting .net8 and .net10 to avoid security vulnerabilities.
- Added `CertRevocationCheckMode` to the `Connection` tab (Native, Enabled, Advisory, Disabled), defaulting to Disabled. A
  `certRevocationCheckMode` value in the connection string takes precedence.
- Updated Snowflake.Data to 6.6.0, which can read the Azure Managed Identity client id from the
  `MANAGED_IDENTITY_CLIENT_ID` environment variable when using `authenticator=WORKLOAD_IDENTITY`.

## [1.2.0] - 2026-10-08

### Fixed

- Updated task package metadata to meet current Frends platform requirements.

## [1.1.0] - 2026-02-23

### Fixed

- Ensure FrendsTaskMetadata.json is included in NuGet package

## [1.0.0] - 2026-02-12

### Added

- Initial implementation
