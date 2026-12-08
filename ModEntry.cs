using HarmonyLib;
using JyGein.Elestrals.Cards.Special;
using JyGein.May.Actions;
using JyGein.May.Artifacts;
using JyGein.May.Cards;
using JyGein.May.External;
using JyGein.May.Features;
using JyGein.May.Midrow;
using JyGein.May.Statuses;
using Microsoft.Extensions.Logging;
using Nanoray.PluginManager;
using Nickel;
using Nickel.Common;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using static Nickel.DeckConfiguration;

namespace JyGein.May;

internal class ModEntry : SimpleMod
{
    //self
    internal static ModEntry Instance { get; private set; } = null!;
    
    //harmony
    internal Harmony Harmony;

    //external apis
    internal IKokoroApi.IV2 KokoroApi;
    internal BjornSudoApi BjornApi;
    internal EddieSudoApi EddieSudoApi;
    internal IEquilynxApi EquilynxApi;
    internal IDestinyApi DestinyApi;

    //localization
    internal ILocalizationProvider<IReadOnlyList<string>> AnyLocalizations { get; }
    internal ILocaleBoundNonNullLocalizationProvider<IReadOnlyList<string>> Localizations { get; }

    //registerables
    private static readonly List<Type> BaseCommonCardTypes = [
        typeof(PieceofPraise),
        typeof(ReflectionofAnger),
        typeof(Belief),
        typeof(CloakofStone),
        typeof(Breath),
        typeof(ConstantGround),
        typeof(Someday),
        typeof(Aspirations),
        typeof(PermissiontoFail),
        typeof(Comfort),
        typeof(Guillotine),
        typeof(ChasingDreams)
    ];
    private static readonly List<Type> BaseUncommonCardTypes = [
        typeof(Determination),
        typeof(DeepBreath),
        typeof(BendingLight),
        typeof(LiquidMinutes),
        typeof(DyingInYourGaze),
        typeof(ShardofStrength),
        typeof(Everywhere),
        typeof(ASingleExistenceCard),
        typeof(HappyTears)
    ];
    private static readonly List<Type> BaseRareCardTypes = [
        typeof(HolyShard),
        typeof(StealingYourTeeth),
        typeof(QuantumFactory),
        typeof(TrustCeremony),
        typeof(Reimagine),
        typeof(Abandoned)
    ];
    private static readonly List<Type> BaseSpecialCardTypes = [
        typeof(CrystalBall),
        typeof(OurBrokenNecks),
        typeof(Cake),
        typeof(MayExe)
    ];
    private static readonly IEnumerable<Type> BaseCardTypes =
        BaseCommonCardTypes
            .Concat(BaseUncommonCardTypes)
            .Concat(BaseRareCardTypes)
            .Concat(BaseSpecialCardTypes);

    private static readonly List<Type> BaseCommonArtifacts = [
        typeof(ExtraVisions),
        typeof(Masks),
        typeof(Echoes),
        typeof(Candle)
    ];
    private static readonly List<Type> BaseBossArtifacts = [
        typeof(ToothPact),
        typeof(NarrowedVision),
        typeof(Contacts)
    ];
    private static readonly IEnumerable<Type> BaseArtifactTypes =
        BaseCommonArtifacts
            .Concat(BaseBossArtifacts);

    private static readonly List<Type> BaseCardActionTypes = [
        typeof(ANeverMoved),
        typeof(ADiscardSelf),
        typeof(AAddCardUpgraded)
    ];

    private static readonly List<Type> BaseStatusManagerTypes = [
        typeof(ToBeReturnedManager),
        typeof(ConstantGroundManager),
        typeof(StealingTeethManager),
        typeof(QuantumFactoryManager),
        typeof(BrittleChargeManager),
        typeof(ReimagineManager)
    ];

    private static readonly List<Type> BaseCardTraitManagerTypes = [
        typeof(OptionalManager),
        typeof(ReversibleManager),
        typeof(SemiDualManager),
        typeof(TriadManager),
        typeof(KaleidoscopeManager)
    ];

    private static readonly List<Type> BaseMidrowTypes = [
        typeof(PaintedBoulder),
        typeof(CrystalTear),
        typeof(PinkCrystalTear)
    ];

    private static readonly IEnumerable<Type> AllRegisterableTypes =
        BaseCardTraitManagerTypes
            .Concat(BaseArtifactTypes)
            .Concat(BaseCardActionTypes)
            .Concat(BaseStatusManagerTypes)
            .Concat(BaseCardTypes)
            .Concat(BaseMidrowTypes);

    //deck entry
    internal IDeckEntry MayDeck { get; }

    //sprite entries
    internal ISpriteEntry DefaultCardBackground { get; }
    internal ISpriteEntry CommonCardBorder { get; }
    internal ISpriteEntry UncommonCardBorder { get; }
    internal ISpriteEntry RareCardBorder { get; }
    internal ISpriteEntry MayPanel { get; }
    internal IReadOnlyList<ISpriteEntry> MayNeutral { get; }
    internal IReadOnlyList<ISpriteEntry> MayGameover { get; }
    internal ISpriteEntry MayMini { get; }

    //constructor
    public ModEntry(IPluginPackage<IModManifest> package, IModHelper helper, ILogger logger) : base(package, helper, logger)
    {
        Instance = this;
        Harmony = new Harmony("JyGein.May");

        //external apis
        KokoroApi = helper.ModRegistry.GetApi<IKokoroApi>("Shockah.Kokoro")!.V2;
        BjornApi = new(helper.ModRegistry.GetApi<IBjornApi>("Shockah.Bjorn", new(1, 1, 2))!);
        EddieSudoApi = new(helper.ModRegistry.GetApi<IEddieApi>("TheJazMaster.Eddie", new(2, 1, 2))!);
        EquilynxApi = helper.ModRegistry.GetApi<IEquilynxApi>("JyGein.Elestrals", new(1, 0, 0))!;
        DestinyApi = helper.ModRegistry.GetApi<IDestinyApi>("Shockah.Destiny", new(1, 2, 6))!;

        AnyLocalizations = new JsonLocalizationProvider(
            tokenExtractor: new SimpleLocalizationTokenExtractor(),
            localeStreamFunction: locale => package.PackageRoot.GetRelativeFile($"i18n/{locale}.json").OpenRead()
        );
        Localizations = new MissingPlaceholderLocalizationProvider<IReadOnlyList<string>>(
            new CurrentLocaleOrEnglishLocalizationProvider<IReadOnlyList<string>>(AnyLocalizations)
        );

        DefaultCardBackground = RegisterSprite(package, "Assets/Card/Background/default_character_cardbackground.png");
        MayPanel = RegisterSprite(package, "Assets/Char_Panel/may.png");
        CommonCardBorder = RegisterSprite(package, "Assets/Card/Border/may_common.png");
        UncommonCardBorder = RegisterSprite(package, "Assets/Card/Border/may_uncommon.png");
        RareCardBorder = RegisterSprite(package, "Assets/Card/Border/may_rare.png");
        MayNeutral = [.. Enumerable.Range(0, 4).Select(i => RegisterSprite(package, $"Assets/Animation/May/may_neutral_{i}.png"))];
        MayGameover = [.. Enumerable.Range(0, 9).Select(i => RegisterSprite(package, $"Assets/Animation/May/may_gameover_{i}.png"))];
        MayMini = RegisterSprite(package, "Assets/Animation/May/may_mini.png");

        MayDeck = helper.Content.Decks.RegisterDeck("MayDeck", new DeckConfiguration()
        {
            Definition = new DeckDef()
            {
                color = new Color("EFC5E5")
            },
            DefaultCardArt = DefaultCardBackground.Sprite,
            BorderSprite = CommonCardBorder.Sprite,
            ShineColorOverride = args => new Color(1, 1, 1, 0),

            Name = AnyLocalizations.Bind(["character", "name"]).Localize,

            CardFrameOverride = (cardFrameOverrideArgs) => cardFrameOverrideArgs.Card.GetMeta().rarity switch { Rarity.rare => RareCardBorder.Sprite, Rarity.uncommon => UncommonCardBorder.Sprite, _ => CommonCardBorder.Sprite }
        });

        foreach (var type in AllRegisterableTypes)
            AccessTools.DeclaredMethod(type, nameof(IRegisterable.Register))?.Invoke(null, [package, helper]);

        helper.Content.Characters.V2.RegisterCharacterAnimation(new CharacterAnimationConfigurationV2()
        {
            CharacterType = MayDeck.UniqueName,

            LoopTag = "neutral",

            Frames = [.. MayNeutral.Select(ISE => ISE.Sprite)]
        });
        helper.Content.Characters.V2.RegisterCharacterAnimation(new CharacterAnimationConfigurationV2()
        {
            CharacterType = MayDeck.UniqueName,

            LoopTag = "squint",

            Frames = [.. MayNeutral.Select(ISE => ISE.Sprite)] //intential (could do a subtle difference, but she's usually unfazed)
        });
        helper.Content.Characters.V2.RegisterCharacterAnimation(new CharacterAnimationConfigurationV2()
        {
            CharacterType = MayDeck.UniqueName,

            LoopTag = "gameover",

            Frames = [.. MayGameover.Select(ISE => ISE.Sprite)]
        });
        helper.Content.Characters.V2.RegisterCharacterAnimation(new CharacterAnimationConfigurationV2()
        {
            CharacterType = MayDeck.UniqueName,

            LoopTag = "mini",

            Frames = [MayMini.Sprite]
        });

        helper.Content.Characters.V2.RegisterPlayableCharacter("May", new PlayableCharacterConfigurationV2()
        {
            Deck = MayDeck.Deck,

            Starters = new()
            {
                cards = [
                    new CrystalBall(),
                    new PieceofPraise(),
                    new ReflectionofAnger()
                ]
            },

            //SoloStarters = new()
            //{
            //    cards = [
            //        new EquilynxEarthStoneCard(),
            //        new EquilynxNexusBlastCard(),
            //        new EquilynxFlowerStoneCard(),
            //        new EquilynxNexusShotCard(),
            //        new DodgeColorless(),
            //        new DroneshiftColorless()
            //    ]
            //},

            Description = AnyLocalizations.Bind(["character", "description"]).Localize,

            BorderSprite = MayPanel.Sprite,
            ExeCardType = typeof(MayExe)
        });

        helper.ModRegistry.AwaitApi<IMoreDifficultiesApi>("TheJazMaster.MoreDifficulties", new SemanticVersion(1, 4, 4), MoreDifficultiesApi =>
        {
            MoreDifficultiesApi.RegisterAltStarters(
                deck: MayDeck.Deck,
                starterDeck: new StarterDeck
                {
                    cards = [
                        new CrystalBall(),
                    new Belief(),
                    new CloakofStone()
                    ]
                }
            );
        });
    }
    
    public static ISpriteEntry RegisterSprite(IPluginPackage<IModManifest> package, string dir)
    {
        return Instance.Helper.Content.Sprites.RegisterSprite(package.PackageRoot.GetRelativeFile(dir));
    }
}

