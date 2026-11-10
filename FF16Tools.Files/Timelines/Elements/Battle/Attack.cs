//---------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: Copyright (C) 2026 Nenkai
// SPDX-License-Identifier: MIT
// SPDX-FileAttributionText: https://github.com/Nenkai/FF16Tools
// SPDX-FileNotice: AI usage and consumption is prohibited. See AGENTS.md for policy.
//---------------------------------------------------------------------------------------

namespace FF16Tools.Files.Timelines.Elements.Battle;

public class Attack : TimelineElementBase, ITimelineRangeElement
{
    public Attack()
    {
        UnionType = TimelineElementType.Attack;
    }

    public int AttackParamId { get; set; }
    public string? Name { get; set; }
    public int Field_0x08 { get; set; }
    public int Field_0x0C { get; set; }
    public string? UnkName2 { get; set; }
    public int Field_0x14 { get; set; }
    public int Field_0x18 { get; set; }
    public int Field_0x1C { get; set; }
    public int Field_0x20 { get; set; }
    public int Field_0x24 { get; set; }

    public override void Read(SmartBinaryStream bs)
    {
        long basePos = bs.Position;
        ReadMeta(bs);

        AttackParamId = bs.ReadInt32();
        Name = bs.ReadStringPointer(basePos);
        Field_0x08 = bs.ReadInt32();
        Field_0x0C = bs.ReadInt32();
        UnkName2 = bs.ReadStringPointer(basePos);
        Field_0x14 = bs.ReadInt32();
        Field_0x18 = bs.ReadInt32();
        Field_0x1C = bs.ReadInt32();
        Field_0x20 = bs.ReadInt32();
        Field_0x24 = bs.ReadInt32();

        bs.Position = basePos + GetSize();
    }

    public override void Write(SmartBinaryStream bs)
    {
        long basePos = bs.Position;
        WriteMeta(bs);

        bs.WriteInt32(AttackParamId);
        bs.AddStringPointer(Name, relativeBaseOffset: basePos);
        bs.WriteInt32(Field_0x08);
        bs.WriteInt32(Field_0x0C);
        bs.AddStringPointer(UnkName2, relativeBaseOffset: basePos);
        bs.WriteInt32(Field_0x14);
        bs.WriteInt32(Field_0x18);
        bs.WriteInt32(Field_0x1C);
        bs.WriteInt32(Field_0x20);
        bs.WriteInt32(Field_0x24);
    }

    public override uint GetSize() => GetMetaSize() + 0x28;
}

