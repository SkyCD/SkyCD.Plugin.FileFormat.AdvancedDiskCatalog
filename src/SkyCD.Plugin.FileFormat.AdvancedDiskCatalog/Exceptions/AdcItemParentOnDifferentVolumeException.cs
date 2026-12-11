namespace SkyCD.Plugin.FileFormat.AdvancedDiskCatalog.Exceptions;

public sealed class AdcItemParentOnDifferentVolumeException(long itemId, long parentId)
    : AdcCorruptException($"item {itemId} parent {parentId} belongs to another volume.");
