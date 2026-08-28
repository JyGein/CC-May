using JyGein.May.External;
using HarmonyLib;
using Microsoft.Extensions.Logging;
using Nanoray.PluginManager;
using Nickel;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using static Nickel.DeckConfiguration;

namespace JyGein.May;

internal class ModEntry : SimpleMod
{
    internal static ModEntry Instance { get; private set; } = null!;
    internal Harmony Harmony;
    internal IKokoroApi.IV2 KokoroApi;
    internal ILocalizationProvider<IReadOnlyList<string>> AnyLocalizations { get; }
    internal ILocaleBoundNonNullLocalizationProvider<IReadOnlyList<string>> Localizations { get; }

    private static readonly List<Type> BaseCommonCardTypes = [
    ];
    private static readonly List<Type> BaseUncommonCardTypes = [
    ];
    private static readonly List<Type> BaseRareCardTypes = [
    ];
    private static readonly List<Type> BaseSpecialCardTypes = [
    ];
    private static readonly IEnumerable<Type> BaseCardTypes =
        BaseCommonCardTypes
            .Concat(BaseUncommonCardTypes)
            .Concat(BaseRareCardTypes)
            .Concat(BaseSpecialCardTypes);

    private static readonly List<Type> BaseCommonArtifacts = [
    ];
    private static readonly List<Type> BaseBossArtifacts = [
    ];
    private static readonly IEnumerable<Type> BaseArtifactTypes =
        BaseCommonArtifacts
            .Concat(BaseBossArtifacts);

    private static readonly IEnumerable<Type> AllRegisterableTypes =
        BaseCardTypes
            .Concat(BaseArtifactTypes);

    internal IDeckEntry MayDeck { get; }
    internal ISpriteEntry DefaultCardBackground { get; }
    internal ISpriteEntry CommonCardBorder { get; }
    internal ISpriteEntry UncommonCardBorder { get; }
    internal ISpriteEntry RareCardBorder { get; }
    public ModEntry(IPluginPackage<IModManifest> package, IModHelper helper, ILogger logger) : base(package, helper, logger)
    {
        Instance = this;
        Harmony = new Harmony("JyGein.May");
        
        //You're probably gonna use kokoro
        KokoroApi = helper.ModRegistry.GetApi<IKokoroApi>("Shockah.Kokoro")!.V2;

        AnyLocalizations = new JsonLocalizationProvider(
            tokenExtractor: new SimpleLocalizationTokenExtractor(),
            localeStreamFunction: locale => package.PackageRoot.GetRelativeFile($"i18n/{locale}.json").OpenRead()
        );
        Localizations = new MissingPlaceholderLocalizationProvider<IReadOnlyList<string>>(
            new CurrentLocaleOrEnglishLocalizationProvider<IReadOnlyList<string>>(AnyLocalizations)
        );

        foreach (var type in AllRegisterableTypes)
            AccessTools.DeclaredMethod(type, nameof(IRegisterable.Register))?.Invoke(null, [package, helper]);

        DefaultCardBackground = RegisterSprite(package, "Assets/Card/Background/default_character_cardbackground.png");
        CommonCardBorder = RegisterSprite(package, "Assets/Card/Border/MayCommon.png");
        UncommonCardBorder = RegisterSprite(package, "Assets/Card/Border/MayUncommon.png");
        RareCardBorder = RegisterSprite(package, "Assets/Card/Border/MayRare.png");

        MayDeck = helper.Content.Decks.RegisterDeck("EquilynxDeck", new DeckConfiguration()
        {
            Definition = new DeckDef()
            {
                color = new Color("EFC5E5")
            },
            DefaultCardArt = DefaultCardBackground.Sprite,
            BorderSprite = DefaultCardBackground.Sprite,

            Name = AnyLocalizations.Bind(["character", "name"]).Localize,

            CardFrameOverride = (cardFrameOverrideArgs) => cardFrameOverrideArgs.Card.GetMeta().rarity switch { Rarity.rare => RareCardBorder.Sprite, Rarity.uncommon => UncommonCardBorder.Sprite, _ => CommonCardBorder.Sprite }
        });
    }
    
    public static ISpriteEntry RegisterSprite(IPluginPackage<IModManifest> package, string dir)
    {
        return Instance.Helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile(dir));
    }
}

