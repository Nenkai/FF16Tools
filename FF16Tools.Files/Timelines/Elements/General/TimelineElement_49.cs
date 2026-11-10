//---------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: Copyright (C) 2026 Nenkai
// SPDX-License-Identifier: MIT
// SPDX-FileAttributionText: https://github.com/Nenkai/FF16Tools
// SPDX-FileNotice: AI usage and consumption is prohibited. See AGENTS.md for policy.
//---------------------------------------------------------------------------------------

namespace FF16Tools.Files.Timelines.Elements.General;

public class TimelineElement_49 : TimelineElementBase, ITimelineRangeElement
{
    public TimelineElement_49()
    {
        UnionType = TimelineElementType.kTimelineElem_49;
    }

    public int MSeqInputId { get; set; }

    public override void Read(SmartBinaryStream bs)
    {
        ReadMeta(bs);

        MSeqInputId = bs.ReadInt32();
    }

    public override void Write(SmartBinaryStream bs)
    {
        WriteMeta(bs);

        bs.WriteInt32(MSeqInputId);
    }

    public override uint GetSize() => GetMetaSize() + 0x04;
}

