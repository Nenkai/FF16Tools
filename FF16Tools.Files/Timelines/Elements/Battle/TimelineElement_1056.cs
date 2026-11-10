//---------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: Copyright (C) 2026 Nenkai
// SPDX-License-Identifier: MIT
// SPDX-FileAttributionText: https://github.com/Nenkai/FF16Tools
// SPDX-FileNotice: AI usage and consumption is prohibited. See AGENTS.md for policy.
//---------------------------------------------------------------------------------------

namespace FF16Tools.Files.Timelines.Elements.Battle;

public class TimelineElement_1056 : TimelineElementBase, ITimelineRangeElement
{
    public TimelineElement_1056()
    {
        UnionType = TimelineElementType.kTimelineElem_1056;
    }

    public int FrameCountMaybe { get; set; }
    public int FrameCountMaybe2 { get; set; }

    public override void Read(SmartBinaryStream bs)
    {
        ReadMeta(bs);

        FrameCountMaybe = bs.ReadInt32();
        FrameCountMaybe2 = bs.ReadInt32();
    }

    public override void Write(SmartBinaryStream bs)
    {
        WriteMeta(bs);

        bs.WriteInt32(FrameCountMaybe);
        bs.WriteInt32(FrameCountMaybe2);
    }

    public override uint GetSize() => GetMetaSize() + 0x08;
}

