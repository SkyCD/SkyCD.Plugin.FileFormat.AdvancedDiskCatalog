using SkyCD.SDK.Services;
using System;
using SkyCD.SDK.Capabilities;
using SkyCD.SDK.Localization;

namespace SkyCD.Plugin.FileFormat.AdvancedDiskCatalog;

public sealed class AdvancedDiskCatalogTranslations : IPluginCapability
{
    public AdvancedDiskCatalogTranslations(ITranslationService registry)
    {
        ArgumentNullException.ThrowIfNull(registry);
        registry.RegisterCatalog(new EmbeddedTranslationCatalog(typeof(AdvancedDiskCatalogTranslations).Assembly,
            "SkyCD.Plugin.FileFormat.AdvancedDiskCatalog.Translations."));
    }
}
