namespace SkyCD.Plugin.FileFormat.AdvancedDiskCatalog.Exceptions;

public sealed class AdcEmptyCategoryNameException(long categoryId)
    : AdcCorruptException($"category {categoryId} has an empty name.");
