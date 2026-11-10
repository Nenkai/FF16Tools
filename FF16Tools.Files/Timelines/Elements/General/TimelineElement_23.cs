//---------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: Copyright (C) 2026 Nenkai
// SPDX-License-Identifier: MIT
// SPDX-FileAttributionText: https://github.com/Nenkai/FF16Tools
// SPDX-FileNotice: AI usage and consumption is prohibited. See AGENTS.md for policy.
//---------------------------------------------------------------------------------------

namespace FF16Tools.Files.Timelines.Elements.General;

public class TimelineElement_23 : TimelineElementBase, ITimelineRangeElement
{
    public TimelineElement_23()
    {
        UnionType = TimelineElementType.kTimelineElem_23;
    }

    public override void Read(SmartBinaryStream bs)
    {
        ReadMeta(bs);
        bs.ReadCheckPadding(0x20);
    }

    public override void Write(SmartBinaryStream bs)
    {
        WriteMeta(bs);

        bs.WritePadding(0x20);
    }

    public override uint GetSize() => GetMetaSize() + 0x20;
}

