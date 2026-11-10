//---------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: Copyright (C) 2026 Nenkai
// SPDX-License-Identifier: MIT
// SPDX-FileAttributionText: https://github.com/Nenkai/FF16Tools
// SPDX-FileNotice: AI usage and consumption is prohibited. See AGENTS.md for policy.
//---------------------------------------------------------------------------------------

namespace FF16Tools.Files.Timelines.Elements.Battle;

public class TimelineElement_1083 : TimelineElementBase, ITimelineRangeElement
{
    public TimelineElement_1083()
    {
        UnionType = TimelineElementType.kTimelineElem_1083;
    }

    public int CommandId { get; set; }

    public override void Read(SmartBinaryStream bs)
    {
        ReadMeta(bs);

        CommandId = bs.ReadInt32();
        bs.ReadCheckPadding(0x20);
    }

    public override void Write(SmartBinaryStream bs)
    {
        WriteMeta(bs);

        bs.WriteInt32(CommandId);
        bs.WritePadding(0x20);
    }

    public override uint GetSize() => GetMetaSize() + 0x24;
}

