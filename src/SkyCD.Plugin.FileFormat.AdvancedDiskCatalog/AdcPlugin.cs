using System;
using SkyCD.SDK.Database.Catalog;
using SkyCD.SDK.Database.Catalog.Items;
using System.IO;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using System.Text.Json;

using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.FileFormats;
using SkyCD.SDK.FileFormats.Detection;
using SkyCD.SDK.FileFormats.Reading;
using SkyCD.Plugin.FileFormat.AdvancedDiskCatalog.Import;
using SkyCD.Plugin.FileFormat.AdvancedDiskCatalog.Parsing;

namespace SkyCD.Plugin.FileFormat.AdvancedDiskCatalog;

/// <summary>
/// Read-only file format capability for ElcomSoft Advanced Disk Catalog databases
/// (<c>.cat</c>, <c>.adc</c>).
/// </summary>
/// <remarks>
/// The <c>.cat</c> extension is shared with Windows Authenticode security catalogs; those are
/// recognized from their DER-encoded PKCS#7 SignedData header and rejected before format parsing.
/// The decoder is documented in <c>FORMAT.md</c>.
/// </remarks>
public sealed class AdcPlugin : IFileReaderCapability, IContentAwareFileFormatCapability
{
    public FileFormatDescriptor SupportedFormat =>
        new(
            FormatId: "advanced-disk-catalog",
            DisplayName: "Advanced Disk Catalog (*.cat, *.adc)",
            Extensions: [".cat", ".adc"],
            MimeTypes: ["application/x-advanced-disk-catalog"],
            CanRead: true,
            CanWrite: false);

    /// <summary>
    /// Claims a stream only when the file name carries a supported extension (when a name is
    /// available) and the content starts with the Advanced Disk Catalog header. Authenticode
    /// security catalogs are never claimed. Preserves the stream position.
    /// </summary>
    public bool CanHandleContent(Stream stream, string? fileName = null)
    {
        if (!stream.CanRead || !AdcDetector.HasSupportedExtension(fileName))
        {
            return false;
        }

        var initialPosition = stream.CanSeek ? stream.Position : -1;
        try
        {
            return AdcDetector.HasCatalogHeader(stream);
        }
        catch
        {
            return false;
        }
        finally
        {
            if (initialPosition >= 0 && stream.CanSeek)
            {
                stream.Position = initialPosition;
            }
        }
    }

    public async Task ReadAsync(string sourcePath, ICatalog catalog, CancellationToken cancellationToken = default)
    {
        var metadata = new Dictionary<string, object?>(StringComparer.Ordinal);
        await catalog.Items.ReplaceAsync(ReadRecordsAsync(sourcePath, metadata, cancellationToken), cancellationToken);
        foreach (var (name, value) in metadata)
        {
            catalog.Properties[name] = value;
        }
    }

    private static async IAsyncEnumerable<CatalogItem> ReadRecordsAsync(
        string sourcePath,
        Dictionary<string, object?> metadata,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        await using var source = new FileStream(sourcePath, FileMode.Open, FileAccess.Read, FileShare.Read,
            bufferSize: 4096, useAsync: true);
        var catalog = await Task.Run(() => AdcReader.Read(source, cancellationToken), cancellationToken);
        var report = AdcReportBuilder.Build(catalog);

        foreach (var record in report.Records)
        {
            cancellationToken.ThrowIfCancellationRequested();
            yield return record;
        }

        cancellationToken.ThrowIfCancellationRequested();
        metadata["advancedDiskCatalogImportSummary"] = JsonSerializer.SerializeToElement(report.Summary, JsonSerializerOptions.Web);
    }
}
