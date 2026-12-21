using SkyCD.SDK.Localization;
using System;
using SkyCD.SDK.Plugins;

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
