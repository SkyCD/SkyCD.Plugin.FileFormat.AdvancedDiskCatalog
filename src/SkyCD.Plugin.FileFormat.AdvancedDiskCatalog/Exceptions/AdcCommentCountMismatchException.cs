namespace SkyCD.Plugin.FileFormat.AdvancedDiskCatalog.Exceptions;

public sealed class AdcCommentCountMismatchException()
    : AdcCorruptException("comment table count does not match the header.");
