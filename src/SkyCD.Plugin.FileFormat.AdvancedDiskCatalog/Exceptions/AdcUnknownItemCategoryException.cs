namespace SkyCD.Plugin.FileFormat.AdvancedDiskCatalog.Exceptions;

public sealed class AdcUnknownItemCategoryException(long itemId, long categoryId)
    : AdcCorruptException($"item {itemId} references unknown category {categoryId}.");
