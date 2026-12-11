namespace SkyCD.Plugin.FileFormat.AdvancedDiskCatalog.Exceptions;

public sealed class AdcCategoryCountMismatchException(long declared, int count)
    : AdcCorruptException($"category count {declared} does not match the {count} category records.");
