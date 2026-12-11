namespace SkyCD.Plugin.FileFormat.AdvancedDiskCatalog.Exceptions;

public sealed class AdcItemParentIsNotFolderException(long itemId, long parentId)
    : AdcCorruptException($"item {itemId} parent {parentId} is not a folder.");
