# Changelog

## [4.0.0] - 2026-12-16

### Changed

- **[Breaking Change]** Updated Snowflake.Data to 6.6.0. Since 5.0.0 the driver no longer performs TLS certificate
  revocation checks by default, so existing processes that relied on revocation checks will no longer have them. To keep
  the previous behavior, set `CertRevocationCheckMode` on the Connection tab to `Native` (or use `Enabled`/`Advisory`).
- Added `CertRevocationCheckMode` to the `Connection` tab (Native, Enabled, Advisory, Disabled), defaulting to Disabled
  like the driver. A `certRevocationCheckMode` value in the connection string takes precedence.
- Added support for .NET 10.
- Update dependencies versions to the latest versions supporting .net8 and .net10 to avoid security vulnerabilities.
- Snowflake.Data 6.x can read the Azure Managed Identity client id from the `MANAGED_IDENTITY_CLIENT_ID` environment
  variable when using `authenticator=WORKLOAD_IDENTITY`.

## [3.0.0] - 2026-11-12

### Changed

- Added structured error details and configurable error handling while retaining the existing error option for
  compatibility.
- Upgraded the task and test projects to .NET 8.
- **[Breaking Change]** Result now rethrows original exception instead of creating a new general one.
- **[Breaking Change]** `ErrorMessage` property has been removed from the `Result` class. Use `Error.Message` instead.
- **[Breaking Change]** Moved `ConnectionString`, `PrivateKeyFilePath`, and `PrivateKeyPassphrase` from the Input tab to
  a new Connection tab.
- **[Breaking Change]** Removed `ThrowExceptionOnError`; use `ThrowErrorOnFailure` instead.

## [2.0.0] - 2025-09-03

### Changed

- [Breaking] Result now returns a dynamic JToken instead of DataTable when using ExecuteReader mode.
- Added support for CancellationToken, thus enabling query cancellation.

## [1.2.0] - 2025-09-03

### Added

- Added support for Snowflake key pair authentication:
  Input.PrivateKeyFilePath: full path to the .p8 private key file.
  Input.PrivateKeyPassphrase: optional passphrase for encrypted private keys.

## [1.1.0] - 2025-02-12

### Changed

- Update:
  Snowflake.Data 2.1.5 -> 4.3.0
  MSTest.TestAdapter 3.8.0 -> 3.8.3
  MSTest.TestFramework 3.8.0 -> 3.8.3

## [1.0.0] - 2024-01-08

### Added

- Initial implementation
