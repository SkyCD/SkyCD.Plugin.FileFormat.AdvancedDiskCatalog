namespace SkyCD.Plugin.FileFormat.AdvancedDiskCatalog.Exceptions;

public sealed class AdcUnknownItemCommentException(long itemId, long commentIndex)
    : AdcCorruptException($"item {itemId} references unknown comment {commentIndex}.");
