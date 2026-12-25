using System.Collections.Generic;

namespace PKHeX.Core;

public sealed record InventoryItem7 : InventoryItem, IItemFreeSpaceIndex, IItemNewFlag
{
    public uint FreeSpaceIndex { get; set; }
    public bool IsNew { get; set; }

    public override void Clear()
    {
        Index = Count = 0;
        FreeSpaceIndex = 0;
        IsNew = false;
    }

    public static InventoryItem7 GetValue(uint value) => new()
    {
        // 10 bit itemID
        // 10 bit count
        // 10 bit freespace index
        // 1  bit new flag
        // 1  bit reserved


        //Changed
        // 16 bit itemID
        // 10 bit count
        // 5  bit freespace index
        // 1  bit new flag
        Index = (int)(value & 0xFFFFu),
        Count = (int)((value >> 16) & 0x3FFu),
        IsNew = (value & 0x80000000) != 0, // 30th bit is "NEW"
        FreeSpaceIndex = ((value >> 26) & 0x1F), // "FREE SPACE" sortIndex
    };

    public uint GetValue(bool setNew, ICollection<int> original)
    {
        // Build Item Value
        uint value = 0;
        value |= (uint)(Index & 0xFFFF);
        value |= (uint)(Count & 0x3FF) << 16;

        bool isNew = IsNew || (setNew && !original.Contains(Index));
        if (isNew)
            value |= 0x80000000;
        value |= (FreeSpaceIndex & 0x1Fu) << 26;
        return value;
    }
}
