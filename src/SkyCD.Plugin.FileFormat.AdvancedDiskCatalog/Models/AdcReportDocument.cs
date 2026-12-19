using System.Collections.Generic;
using SkyCD.SDK.Models;
using SkyCD.SDK.Capabilities.Catalog;

namespace SkyCD.Plugin.FileFormat.AdvancedDiskCatalog.Models;

public sealed record AdcReportDocument(IReadOnlyList<CatalogItem> Records, AdcImportSummary Summary);
