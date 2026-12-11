namespace SkyCD.Plugin.FileFormat.AdvancedDiskCatalog.Exceptions;

public sealed class AdcEmptyItemNameException(long itemId)
    : AdcCorruptException($"item {itemId} has an empty name.");
