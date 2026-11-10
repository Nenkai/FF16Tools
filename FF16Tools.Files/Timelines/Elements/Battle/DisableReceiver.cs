//---------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: Copyright (C) 2026 Nenkai
// SPDX-License-Identifier: MIT
// SPDX-FileAttributionText: https://github.com/Nenkai/FF16Tools
// SPDX-FileNotice: AI usage and consumption is prohibited. See AGENTS.md for policy.
//---------------------------------------------------------------------------------------

namespace FF16Tools.Files.Timelines.Elements.Battle;

public class DisableReceiver : TimelineElementBase, ITimelineRangeElement
{
    public DisableReceiver()
    {
        UnionType = TimelineElementType.DisableReceiver;
    }

    public string? Name { get; set; }
    public int Field_0x04 { get; set; }
    public int Field_0x08 { get; set; }

    public override void Read(SmartBinaryStream bs)
    {
        long basePos = bs.Position;
        ReadMeta(bs);

        Name = bs.ReadStringPointer(basePos);
        Field_0x04 = bs.ReadInt32();
        Field_0x08 = bs.ReadInt32();
        bs.ReadCheckPadding(0x04);
    }

    public override void Write(SmartBinaryStream bs)
    {
        long baseMetaPos = bs.Position;
        WriteMeta(bs);

        bs.AddStringPointer(Name, relativeBaseOffset: baseMetaPos);
        bs.WriteInt32(Field_0x04);
        bs.WriteInt32(Field_0x08);
        bs.WritePadding(0x04);
    }

    public override uint GetSize() => GetMetaSize() + 0x10;
}

