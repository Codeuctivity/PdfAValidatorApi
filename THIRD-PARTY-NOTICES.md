# Third-party components

Codeuctivity.PdfAValidator (AGPL-3.0-only) embeds the following programs as resources.
They are unpacked at runtime and executed as separate processes; they are not linked
into this library.

## veraPDF 1.30.1

- Use: PDF/A validation, all platforms (`VeraPdf.zip`, built from the official installer,
  see `VeraPdfVersion` in `PdfAValidator/PdfAValidator.csproj`)
- License: dual-licensed, GPL-3.0-or-later or MPL-2.0; redistributed here under MPL-2.0
- Source: <https://github.com/veraPDF/veraPDF-apps/tree/v1.30.1>,
  <https://github.com/veraPDF/veraPDF-library/tree/v1.30.1>

## OpenJDK 8u202-b08 JRE (AdoptOpenJDK build)

- Use: Java runtime for veraPDF, Windows only (`Java.zip`)
- License: GPL-2.0-only with the Classpath Exception (OpenJDK Assembly Exception).
  The full license texts (`LICENSE`, `ASSEMBLY_EXCEPTION`, `THIRD_PARTY_README`) are included in `Java.zip`.
- Source: attached to every GitHub release of this package from 4.0.335 on as `openjdk-jdk8u202-b08-source.tar.gz`
  (<https://github.com/Codeuctivity/PdfAValidatorApi/releases>); upstream tag:
  <https://github.com/AdoptOpenJDK/openjdk-jdk8u/tree/jdk8u202-b08>
