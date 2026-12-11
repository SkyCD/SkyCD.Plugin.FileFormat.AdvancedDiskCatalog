using System;
using System.IO;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text.Json;
using SkyCD.SDK.Capabilities.Catalog;
using System.Threading;
using System.Threading.Tasks;
using SkyCD.SDK.Capabilities.FileFormats;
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
public sealed class AdcPlugin : IFileReader, IContentAwareFileFormatCapability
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

    public FileReadResult ReadAsync(string sourcePath, CancellationToken cancellationToken = default)
    {
        var metadata = new Dictionary<string, object?>(StringComparer.Ordinal);
        return new FileReadResult(ReadRecordsAsync(sourcePath, metadata, cancellationToken),
            new ReadOnlyDictionary<string, object?>(metadata));
    }

    private static async IAsyncEnumerable<CatalogRecord> ReadRecordsAsync(
        string sourcePath,
        Dictionary<string, object?> metadata,
        [EnumeratorCancellation] CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        await using var source = new FileStream(sourcePath, FileMode.Open, FileAccess.Read, FileShare.Read,
            bufferSize: 4096, useAsync: true);
        var catalog = await Task.Run(() => AdcReader.Read(source, cancellationToken), cancellationToken);
        var report = AdcReportBuilder.Build(catalog);

        foreach (var row in report.Rows)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var kind = (string)row["kind"]! switch
            {
                "media" => CatalogRecordKind.Media,
                "folder" => CatalogRecordKind.Folder,
                _ => CatalogRecordKind.File
            };
            yield return new CatalogRecord((string)row["nodeId"]!, (string)row["name"]!, kind)
            {
                ParentId = (string?)row["parentId"],
                Size = long.TryParse((string)row["sizeBytes"]!, NumberStyles.None, CultureInfo.InvariantCulture,
                    out var size) ? size : 0,
                Properties = (Dictionary<string, object?>)row["properties"]!
            };
        }

        cancellationToken.ThrowIfCancellationRequested();
        metadata["advancedDiskCatalogImportSummary"] = JsonSerializer.SerializeToElement(report.Summary, JsonSerializerOptions.Web);
    }
}
