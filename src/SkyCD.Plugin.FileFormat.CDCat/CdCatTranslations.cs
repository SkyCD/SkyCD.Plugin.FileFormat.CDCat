using SkyCD.SDK.Localization;
using System;
using SkyCD.SDK.Plugins;

namespace SkyCD.Plugin.FileFormat.CDCat;

public sealed class CdCatTranslations : IPluginCapability
{
    public CdCatTranslations(ITranslationService registry)
    {
        ArgumentNullException.ThrowIfNull(registry);
        registry.RegisterCatalog(new EmbeddedTranslationCatalog(typeof(CdCatTranslations).Assembly,
            "SkyCD.Plugin.FileFormat.CDCat.Translations."));
    }
}
