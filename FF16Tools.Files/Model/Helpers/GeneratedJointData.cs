//---------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: Copyright (C) 2026 Nenkai
// SPDX-License-Identifier: MIT
// SPDX-FileAttributionText: https://github.com/Nenkai/FF16Tools
// SPDX-FileNotice: AI usage and consumption is prohibited. See AGENTS.md for policy.
//---------------------------------------------------------------------------------------

namespace FF16Tools.Files.Model.Helpers;

public class GeneratedJointData
{
    public string Name { get; set; }
    public int Index { get; set; }
    public JointEntry Joint { get; set; }
    public MdlJointBounding Bounding { get; set; }

    public GeneratedJointData(string name, int index, JointEntry joint, MdlJointBounding bounding)
    {
        Name = name;
        Index = index;
        Joint = joint;
        Bounding = bounding;
    }
}
