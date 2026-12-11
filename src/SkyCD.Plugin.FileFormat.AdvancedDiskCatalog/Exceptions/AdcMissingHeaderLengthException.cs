namespace SkyCD.Plugin.FileFormat.AdvancedDiskCatalog.Exceptions;

public sealed class AdcMissingHeaderLengthException()
    : AdcCorruptException("missing the ADC.Catalog header length.");
