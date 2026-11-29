# Advanced Disk Catalog plugin for SkyCD

Imports ElcomSoft Advanced Disk Catalog 1.x databases (.cat and .adc), including volumes, folders, files, comments, and categories.

[Visit the archived ElcomSoft Advanced Disk Catalog product page](https://web.archive.org/web/20160419232620/https://www.elcomsoft.com/adc.html).

## Install and use

In SkyCD 3, open Options, browse the plugin marketplace for **Advanced Disk Catalog**, and install it. Restart SkyCD, then use File > Open to select your catalog.

## Run the tests

Use .NET 10 and read access to the SkyCD GitHub Packages NuGet source.

    dotnet test tests/SkyCD.Plugin.FileFormat.AdvancedDiskCatalog.Tests/SkyCD.Plugin.FileFormat.AdvancedDiskCatalog.Tests.csproj -c Release

To also run the SkyCD host integration tests, pass -p:SkyCdHostRoot=<absolute path to a SkyCD checkout>.

## License

[MIT](LICENSE).
