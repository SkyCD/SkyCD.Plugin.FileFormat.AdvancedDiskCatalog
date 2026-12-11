namespace SkyCD.Plugin.FileFormat.AdvancedDiskCatalog.Exceptions;

public sealed class AdcUnknownItemVolumeException(long itemId, long volumeId)
    : AdcCorruptException($"item {itemId} references unknown volume {volumeId}.");
