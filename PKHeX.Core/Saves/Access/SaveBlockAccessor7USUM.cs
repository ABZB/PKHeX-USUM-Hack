using System.Collections.Generic;

namespace PKHeX.Core;

/// <summary>
/// Information for Accessing individual blocks within a <see cref="SAV7USUM"/>.
/// </summary>
public sealed class SaveBlockAccessor7USUM : ISaveBlockAccessor<BlockInfo7>, ISaveBlock7USUM
{
    public const int BlockMetadataOffset = SaveUtil.SIZE_G7USUM - 0x200;
    private const int boUU = BlockMetadataOffset;

    private static readonly BlockInfo7[] BlockInfoUSUM =
    [
        new(boUU, 00, 0x00000, 0x02000), // 00 MyItem
        new(boUU, 01, 0x02000, 0x0007C), // 01 Situation
        new(boUU, 02, 0x02200, 0x00014), // 02 RandomGroup
        new(boUU, 03, 0x02400, 0x000C0), // 03 MyStatus
        new(boUU, 04, 0x02600, 0x0061C), // 04 PokePartySave
        new(boUU, 05, 0x02E00, 0x00E00), // 05 EventWork
        new(boUU, 06, 0x03C00, 0x00F78), // 06 ZukanData
        new(boUU, 07, 0x04C00, 0x00228), // 07 GtsData
        new(boUU, 08, 0x05000, 0x0030C), // 08 UnionPokemon
        new(boUU, 09, 0x05400, 0x001FC), // 09 Misc
        new(boUU, 10, 0x05600, 0x0004C), // 10 FieldMenu
        new(boUU, 11, 0x05800, 0x00004), // 11 ConfigSave
        new(boUU, 12, 0x05A00, 0x00058), // 12 GameTime
        new(boUU, 13, 0x05C00, 0x005E6), // 13 BOX
        new(boUU, 14, 0x06200, 0x36600), // 14 BoxPokemon
        new(boUU, 15, 0x3C800, 0x0572C), // 15 ResortSave
        new(boUU, 16, 0x42000, 0x00008), // 16 PlayTime
        new(boUU, 17, 0x42200, 0x01218), // 17 FieldMoveModelSave
        new(boUU, 18, 0x43600, 0x01A08), // 18 Fashion
        new(boUU, 19, 0x45200, 0x06408), // 19 JoinFestaPersonalSave
        new(boUU, 20, 0x4B800, 0x06408), // 20 JoinFestaPersonalSave
        new(boUU, 21, 0x51E00, 0x03998), // 21 JoinFestaDataSave
        new(boUU, 22, 0x55800, 0x00100), // 22 BerrySpot
        new(boUU, 23, 0x55A00, 0x00100), // 23 FishingSpot
        new(boUU, 24, 0x55C00, 0x10528), // 24 LiveMatchData
        new(boUU, 25, 0x66200, 0x00204), // 25 BattleSpotData
        new(boUU, 26, 0x66600, 0x00B60), // 26 PokeFinderSave
        new(boUU, 27, 0x67200, 0x03F50), // 27 MysteryGiftSave
        new(boUU, 28, 0x6B200, 0x00358), // 28 Record
        new(boUU, 29, 0x6B600, 0x00728), // 29 ValidationSave
        new(boUU, 30, 0x6BE00, 0x00200), // 30 GameSyncSave
        new(boUU, 31, 0x6C000, 0x00718), // 31 PokeDiarySave
        new(boUU, 32, 0x6C800, 0x001FC), // 32 BattleInstSave
        new(boUU, 33, 0x6CA00, 0x00200), // 33 Sodateya
        new(boUU, 34, 0x6CC00, 0x00120), // 34 WeatherSave
        new(boUU, 35, 0x6CE00, 0x001C8), // 35 QRReaderSaveData
        new(boUU, 36, 0x6D000, 0x00200), // 36 TurtleSalmonSave
        new(boUU, 37, 0x6D200, 0x0039C), // 37 BattleFesSave
        new(boUU, 38, 0x6D600, 0x00400), // 38 FinderStudioSave
    ];

    public SaveBlockAccessor7USUM(SAV7USUM sav)
    {
        var bi = BlockInfo;

        Items = new MyItem7USUM(sav, 0);
        Situation = new Situation7(sav, bi[01].Offset);
        MyStatus = new MyStatus7(sav, bi[03].Offset);
        Fame = new HallOfFame7(sav, bi[05].Offset + 0xA3C);
        Zukan = new Zukan7(sav, bi[06].Offset, 0x550);
        Misc = new Misc7(sav, bi[09].Offset);
        FieldMenu = new FieldMenu7(sav, bi[10].Offset);
        Config = new ConfigSave7(sav, bi[11].Offset);
        GameTime = new GameTime7(sav, bi[12].Offset);
        BoxLayout = new BoxLayout7(sav, bi[13].Offset);
        ResortSave = new ResortSave7(sav, bi[15].Offset);
        Played = new PlayTime6(sav, bi[16].Offset);
        Overworld = new FieldMoveModelSave7(sav, bi[17].Offset);
        Fashion = new FashionBlock7(sav, bi[18].Offset);
        Festa = new JoinFesta7(sav, bi[21].Offset);
        PokeFinder = new PokeFinder7(sav, bi[26].Offset);
        MysteryGift = new MysteryBlock7(sav, bi[27].Offset);
        Records = new RecordBlock7USUM(sav, bi[28].Offset);
        BattleTree = new BattleTree7(sav, bi[32].Offset);
        Daycare = new Daycare7(sav, bi[33].Offset);
        BattleAgency = new BattleAgency7(sav, bi[37].Offset);
    }

    public IReadOnlyList<BlockInfo7> BlockInfo => BlockInfoUSUM;

    public MyItem Items { get; }
    public MysteryBlock7 MysteryGift { get; }
    public PokeFinder7 PokeFinder { get; }
    public JoinFesta7 Festa { get; }
    public Daycare7 Daycare { get; }
    public RecordBlock6 Records { get; }
    public PlayTime6 Played { get; }
    public MyStatus7 MyStatus { get; }
    public FieldMoveModelSave7 Overworld { get; }
    public Situation7 Situation { get; }
    public ConfigSave7 Config { get; }
    public GameTime7 GameTime { get; }
    public Misc7 Misc { get; }
    public Zukan7 Zukan { get; }
    public BoxLayout7 BoxLayout { get; }
    public BattleTree7 BattleTree { get; }
    public ResortSave7 ResortSave { get; }
    public FieldMenu7 FieldMenu { get; }
    public FashionBlock7 Fashion { get; }
    public HallOfFame7 Fame { get; }
    public BattleAgency7 BattleAgency { get; }
}
