//---------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: Copyright (C) 2026 Nenkai
// SPDX-License-Identifier: MIT
// SPDX-FileAttributionText: https://github.com/Nenkai/FF16Tools
// SPDX-FileNotice: AI usage and consumption is prohibited. See AGENTS.md for policy.
//---------------------------------------------------------------------------------------

namespace FF16Tools.Files.Timelines.Elements.Battle;

public class TimelineElement_1008 : TimelineElementBase, ITimelineRangeElement
{
    public TimelineElement_1008()
    {
        UnionType = TimelineElementType.kTimelineElem_1008;
    }

    public override void Read(SmartBinaryStream bs)
    {
        ReadMeta(bs);
    }

    public override void Write(SmartBinaryStream bs)
    {
        WriteMeta(bs);
    }

    public override uint GetSize() => GetMetaSize();
}

