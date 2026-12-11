namespace SkyCD.Plugin.FileFormat.AdvancedDiskCatalog.Exceptions;

public sealed class AdcReservedPropertyEncodingException(int descriptor)
    : AdcCorruptException($"property descriptor 0x{descriptor:X2} uses the reserved encoding.");
