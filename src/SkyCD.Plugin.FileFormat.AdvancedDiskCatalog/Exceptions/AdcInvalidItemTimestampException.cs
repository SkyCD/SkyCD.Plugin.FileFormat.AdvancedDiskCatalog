namespace SkyCD.Plugin.FileFormat.AdvancedDiskCatalog.Exceptions;

public sealed class AdcInvalidItemTimestampException(long itemId, string field)
    : AdcCorruptException($"item {itemId} has an invalid {field} timestamp.");
