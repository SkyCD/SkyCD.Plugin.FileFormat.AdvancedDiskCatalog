namespace SkyCD.Plugin.FileFormat.AdvancedDiskCatalog.Exceptions;

public sealed class AdcRecordCountMismatchException(long count)
    : AdcCorruptException($"record count {count} does not match the body length.");
