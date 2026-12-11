namespace SkyCD.Plugin.FileFormat.AdvancedDiskCatalog.Exceptions;

public sealed class AdcInvalidUtf16Exception(string what)
    : AdcCorruptException($"{what} is not valid UTF-16.");
