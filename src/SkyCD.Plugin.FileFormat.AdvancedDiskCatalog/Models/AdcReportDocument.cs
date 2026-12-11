using System.Collections.Generic;
using SkyCD.SDK.Capabilities.Catalog;

namespace SkyCD.Plugin.FileFormat.AdvancedDiskCatalog.Models;

public sealed record AdcReportDocument(IReadOnlyList<CatalogRecord> Records, AdcImportSummary Summary);
