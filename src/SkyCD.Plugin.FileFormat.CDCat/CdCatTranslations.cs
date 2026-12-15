using SkyCD.SDK.Services;
using System;
using SkyCD.SDK.Capabilities;
using SkyCD.SDK.Localization;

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
