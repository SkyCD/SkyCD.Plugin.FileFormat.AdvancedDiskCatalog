namespace SkyCD.Plugin.FileFormat.AdvancedDiskCatalog.Exceptions;

public sealed class AdcUnreadPayloadException(long index, long byteCount)
    : AdcCorruptException($"record {index} has {byteCount} unread payload bytes.");
