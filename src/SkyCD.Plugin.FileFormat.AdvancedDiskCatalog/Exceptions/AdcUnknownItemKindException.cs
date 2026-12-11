namespace SkyCD.Plugin.FileFormat.AdvancedDiskCatalog.Exceptions;

public sealed class AdcUnknownItemKindException(long itemId, int kind)
    : AdcCorruptException($"item {itemId} has unknown kind {kind}.");
