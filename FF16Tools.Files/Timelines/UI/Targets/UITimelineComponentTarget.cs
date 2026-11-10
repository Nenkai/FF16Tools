//---------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: Copyright (C) 2026 Nenkai
// SPDX-License-Identifier: MIT
// SPDX-FileAttributionText: https://github.com/Nenkai/FF16Tools
// SPDX-FileNotice: AI usage and consumption is prohibited. See AGENTS.md for policy.
//---------------------------------------------------------------------------------------

namespace FF16Tools.Files.Timelines.UI.Targets;

public class UITimelineComponentTarget : TimelineTargetBase
{
    public string ComponentName { get; set; }

    public override uint GetSize()
    {
        return 0x2C;
    }

    public override void Read(SmartBinaryStream bs)
    {
        long basePos = bs.Position;
        base.Read(bs);
        ComponentName = bs.ReadStringPointer(basePos);
    }

    public override void Write(SmartBinaryStream bs)
    {
        long basePos = bs.Position;

        base.Write(bs);
        bs.AddStringPointer(ComponentName, basePos);
    }
}
