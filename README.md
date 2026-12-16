[![License](https://img.shields.io/github/license/SkyCD/SkyCD.Plugin.FileFormat.AdvancedDiskCatalog?style=flat-square)](LICENSE)
[![Latest release](https://img.shields.io/github/v/release/SkyCD/SkyCD.Plugin.FileFormat.AdvancedDiskCatalog?style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.FileFormat.AdvancedDiskCatalog/releases)
[![Build status](https://img.shields.io/github/actions/workflow/status/SkyCD/SkyCD.Plugin.FileFormat.AdvancedDiskCatalog/plugin-tests.yml?branch=main&style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.FileFormat.AdvancedDiskCatalog/actions/workflows/plugin-tests.yml?branch=main)
[![Downloads](https://img.shields.io/github/downloads/SkyCD/SkyCD.Plugin.FileFormat.AdvancedDiskCatalog/total?style=flat-square)](https://github.com/SkyCD/SkyCD.Plugin.FileFormat.AdvancedDiskCatalog/releases)
[![SkyCD v3.0+](https://img.shields.io/badge/SkyCD-v3.0%2B-blue?style=flat-square)](https://github.com/SkyCD/SkyCD/releases)

# Advanced Disk Catalog

[ElcomSoft Advanced Disk Catalog](https://web.archive.org/web/20160419232620/https://www.elcomsoft.com/adc.html)
was an old Windows program that kept one file describing everything you had catalogued: the discs
and disks it recorded, the folders and files on them, their sizes and dates, your own notes, and the
categories you assigned. This plugin reads those databases (`.cat` and `.adc`), so the whole list
appears in SkyCD as an ordinary catalog you can browse, open and search. Reading is one way only:
the database file is never changed, and SkyCD cannot save this format back. A `.cat` file that
belongs to [Windows](https://www.microsoft.com/en-us/windows) security catalogs is recognised and
reported instead of being imported by mistake.

## Installation

### From the SkyCD marketplace (recommended)

1. Open SkyCD and go to **Options → Plugins**.
2. Search for "Advanced Disk Catalog" in the marketplace and choose **Install**.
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

## Usage

1. Install the plugin as above. It adds no settings page and no window of its own; it works when
   you open a catalog file.
2. Choose **File → Open…**, set the file type list to **Advanced Disk Catalog (*.cat, *.adc)** (or
   **All supported files**) and pick a database, for example `music-collection.cat`.
3. SkyCD loads it as a catalog. Every disc the database recorded becomes a top level entry: its
   label when it has one, for example `Greatest Hits CD`, otherwise a name such as `Volume 1`. The
   folders and files catalogued on that disc sit underneath it, each with the name and size the
   database stored.
4. Select an entry and choose **Properties**. The properties window lists what the database kept for
   that entry: your note under `Comments` (for example `bought at a car boot sale`), the categories
   under `Categories` (for example `Music; 1990s`), the dates under `AdcCreatedUtc`,
   `AdcModifiedUtc` and `AdcAccessedUtc`, and the DOS attributes under `AdcAttributes`. A disc
   entry also carries `AdcVolumeType` (for example `CD-ROM`), `AdcCapacityBytes` and
   `AdcSerialNumber`.
5. Choose **Find…** to search the imported names, so a folder name or `readme.txt` leads you to the
   entry inside any of the catalogued discs.
6. The database stays read-only. A file that is not version 1.x of the format, or that ends in the
   middle of a record, is reported as a read error instead of being imported half complete. A
   Windows security catalog that also uses `.cat` gets its own message asking for an Advanced Disk
   Catalog database.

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

Licensed under [MIT](LICENSE).