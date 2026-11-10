//---------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: Copyright (C) 2026 Nenkai
// SPDX-License-Identifier: MIT
// SPDX-FileAttributionText: https://github.com/Nenkai/FF16Tools
// SPDX-FileNotice: AI usage and consumption is prohibited. See AGENTS.md for policy.
//---------------------------------------------------------------------------------------

namespace FF16Tools.Files.Timelines.Elements.General;

public class AttachWeaponTemporaryRange : TimelineElementBase, ITimelineRangeElement
{
    public AttachWeaponTemporaryRange()
    {
        UnionType = TimelineElementType.AttachWeaponTemporaryRange;
    }

    public int Field_0x00 { get; set; }
    public int Field_0x04 { get; set; }

    public override void Read(SmartBinaryStream bs)
    {
        ReadMeta(bs);

        Field_0x00 = bs.ReadInt32();
        Field_0x04 = bs.ReadInt32();
    }

    public override void Write(SmartBinaryStream bs)
    {
        WriteMeta(bs);

        bs.WriteInt32(Field_0x00);
        bs.WriteInt32(Field_0x04);
    }

    public override uint GetSize() => GetMetaSize() + 0x08;
}

