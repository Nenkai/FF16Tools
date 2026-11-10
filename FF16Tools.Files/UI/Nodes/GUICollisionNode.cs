//---------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: Copyright (C) 2026 Nenkai
// SPDX-License-Identifier: MIT
// SPDX-FileAttributionText: https://github.com/Nenkai/FF16Tools
// SPDX-FileNotice: AI usage and consumption is prohibited. See AGENTS.md for policy.
//---------------------------------------------------------------------------------------

using FF16Tools.Files.UI.Nodes.Data;

namespace FF16Tools.Files.UI.Nodes;

public class GUICollisionNode : GUINodeBase<GUICollisionNodeData>
{
    public GUICollisionNode()
    {
        NodeType = GUINodeType.CollisionNode;
    }

    public override uint GetSize()
    {
        return base.GetSize() + 0x20;
    }

    public override void Read(SmartBinaryStream bs)
    {
        base.Read(bs);
        bs.ReadCheckPadding(0x20);
    }

    public override void WriteExtraData(SmartBinaryStream bs, long basePos, ref long lastDataOffset)
    {
        bs.WritePadding(0x20);
    }
}
