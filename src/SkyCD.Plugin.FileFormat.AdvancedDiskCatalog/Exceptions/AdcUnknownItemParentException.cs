namespace SkyCD.Plugin.FileFormat.AdvancedDiskCatalog.Exceptions;

public sealed class AdcUnknownItemParentException(long itemId, long parentId)
    : AdcCorruptException($"item {itemId} references unknown parent {parentId}.");
