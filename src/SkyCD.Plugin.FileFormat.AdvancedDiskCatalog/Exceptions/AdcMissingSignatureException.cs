namespace SkyCD.Plugin.FileFormat.AdvancedDiskCatalog.Exceptions;

public sealed class AdcMissingSignatureException()
    : AdcCorruptException("missing the ADC.Catalog signature.");
