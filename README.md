[![License](https://img.shields.io/github/license/SkyCD/SkyCD.Plugin.FileFormat.AdvancedDiskCatalog?style=flat-square)](LICENSE)
[![Latest release](https://img.shields.io/github/v/release/SkyCD/SkyCD.Plugin.FileFormat.AdvancedDiskCatalog?style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.FileFormat.AdvancedDiskCatalog/releases)
[![Build status](https://img.shields.io/github/actions/workflow/status/SkyCD/SkyCD.Plugin.FileFormat.AdvancedDiskCatalog/plugin-tests.yml?branch=main&style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.FileFormat.AdvancedDiskCatalog/actions/workflows/plugin-tests.yml?branch=main)
[![Downloads](https://img.shields.io/github/downloads/SkyCD/SkyCD.Plugin.FileFormat.AdvancedDiskCatalog/total?style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.FileFormat.AdvancedDiskCatalog/releases)
[![SkyCD v3.0+](https://img.shields.io/badge/SkyCD-v3.0%2B-blue?style=flat-square)](https://github.com/SkyCD/SkyCD/releases)

# Advanced Disk Catalog Fileformats (readonly)

This plugin lets SkyCD open the catalogs written by
[ElcomSoft Advanced Disk Catalog](https://web.archive.org/web/20160419232620/https://www.elcomsoft.com/adc.html),
an old program for [Windows](https://www.microsoft.com/en-us/windows) that keeps one file listing
everything you had catalogued. With it installed, that file appears in SkyCD as an ordinary catalog:
you can browse the discs, folders and files it recorded, search for entries, and see the details it
stored, such as sizes, dates, your own notes and the categories you assigned. Reading is one way
only: SkyCD never changes the original file and cannot save this format back.

## Installation

### From the SkyCD marketplace (recommended)

1. Open SkyCD and go to **Options → Plugins**.
2. Search for "Advanced Disk Catalog Fileformats (readonly)" in the marketplace and choose **Install**.
3. SkyCD activates the plugin; restart is not required.

### Manual installation

1. Download the latest `SkyCD.Plugin.FileFormat.AdvancedDiskCatalog.<version>.nupkg` from the
   [releases page](https://github.com/SkyCD/SkyCD.Plugin.FileFormat.AdvancedDiskCatalog/releases).
2. A `.nupkg` file is a ZIP archive: extract it and copy the files from `lib/net10.0/` (the plugin
   assembly and its `.deps.json`) into a new folder under your SkyCD plugin folder (set under
   **Options → Plugins → Plugin folder**).
3. In **Options → Plugins**, rescan the plugin folder if SkyCD does not pick the plugin up.

The plugin is also published to the SkyCD marketplace feed, so a private deployment can install it
from there.

## Opening a catalog

Choose **File → Open…** (`Ctrl+O`), set the file type list to
**Advanced Disk Catalog (\*.cat, \*.adc)** or **All supported files**, and pick a catalog file, for
example `music-collection.cat`. SkyCD loads it as a catalog. The plugin adds no settings page and no
window of its own.

## What this plugin supports

Imported from each catalog file:

- **Discs**: each disc the program catalogued becomes a top level entry, named after its label, for
  example `Greatest Hits CD`, or `Volume 1` when it has no label.
- **Folders and files** on those discs, in the order and nesting the catalog recorded, each with the
  name and size it stored.
- **Details on a disc**: `AdcVolumeType` (`CD-ROM`, `DVD`, `Fixed`, `Removable`, `Network` or
  `RAM disk`), `AdcVolumeTypeCode`, `AdcSerialNumber`, `AdcCapacityBytes`, `AdcVolumeFlags`,
  `AdcVolumeId`, and `AdcSourcePath` when the catalog recorded where the disc came from.
- **Details on a folder or file**: `Comments` for your note, for example
  `bought at a car boot sale`; `Categories` for the category names separated by semicolons, for
  example `Music; 1990s`, with their numbers under `AdcCategoryIds`; `AdcCreatedUtc`,
  `AdcModifiedUtc` and `AdcAccessedUtc` when the catalog recorded them; `AdcAttributes` with the
  names under `AdcAttributeNames`; and `AdcItemId`, `AdcVolumeId` and `AdcTypeCode`.
- **Optional properties**: every optional property the catalog stores is kept under an `AdcProp_`
  key, in the order `AdcPropertyOrder` lists, so nothing is dropped. A record type the decoder does
  not know is skipped and counted in the import summary instead of being guessed at.

Not supported:

- **Saving back**: SkyCD cannot write or export this format; the original file is never changed.
- **Other versions**: only version 1.x imports. A catalog with another major version is reported as
  unsupported.
- **Limits**: a catalog file over 256 MiB, one with more than 1,000,000 records, or one whose folders
  and files nest more than 256 levels deep is reported as exceeding a supported import limit.
- **Windows security catalogs**: the `.cat` extension is used by those files as well. SkyCD
  recognises one and asks for an Advanced Disk Catalog database instead of importing the wrong file.
- **Broken records**: a file that ends in the middle of a record, has duplicate identifiers, or
  points an entry at a parent, category, comment or disc that is missing produces an error message
  instead of a half imported catalog.

## Contributing

- Report bugs and request features through [GitHub Issues](https://github.com/SkyCD/SkyCD.Plugin.FileFormat.AdvancedDiskCatalog/issues).
- To fix a bug or add a feature, fork the repository and open a pull request against `main`.
- Development setup: the current .NET SDK, at the version pinned in `global.json`. The plugin and
  its reader tests build from the published `SkyCD.SDK` package, so no SkyCD checkout is needed for
  them. The host integration tests do need one: check out
  [SkyCD](https://github.com/SkyCD/SkyCD) at `main` and pass its path as `-p:SkyCDHostRoot=<path>`.
  Restore needs access to the SkyCD GitHub Packages feed configured in `NuGet.Config`.
- Build and test. The repository has no solution file, so build the projects directly:

      dotnet build src/SkyCD.Plugin.FileFormat.AdvancedDiskCatalog/SkyCD.Plugin.FileFormat.AdvancedDiskCatalog.csproj -c Release
      dotnet test tests/SkyCD.Plugin.FileFormat.AdvancedDiskCatalog.Tests/SkyCD.Plugin.FileFormat.AdvancedDiskCatalog.Tests.csproj -c Release

  Add `-p:SkyCDHostRoot=<path to a SkyCD checkout>` to the test command to also run the integration
  tests against the host.
- The database layout is written down in
  [FORMAT.md](src/SkyCD.Plugin.FileFormat.AdvancedDiskCatalog/FORMAT.md). The test catalogs are
  synthetic files committed under `tests/SkyCD.Plugin.FileFormat.AdvancedDiskCatalog.Tests/Fixtures`,
  so running the tests needs no Advanced Disk Catalog installation.