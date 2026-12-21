using System.Collections.Generic;
using SkyCD.SDK.Database.Catalog.Items;


namespace SkyCD.Plugin.FileFormat.AdvancedDiskCatalog.Models;

public sealed record AdcReportDocument(IReadOnlyList<CatalogItem> Records, AdcImportSummary Summary);
