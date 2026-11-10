//---------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: Copyright (C) 2026 Nenkai
// SPDX-License-Identifier: MIT
// SPDX-FileAttributionText: https://github.com/Nenkai/FF16Tools
// SPDX-FileNotice: AI usage and consumption is prohibited. See AGENTS.md for policy.
//---------------------------------------------------------------------------------------

using FF16Tools.Files.UI.Assets;
using FF16Tools.Files.UI.Nodes.Data;

namespace FF16Tools.Files.UI.Nodes;

public class GUIMaskNode : GUINodeBase<GUIMaskNodeData>
{
    public UIAssetReference MaskAsset { get; set; }
    public string MaskNameUnk { get; set; }

    public override uint GetSize()
    {
        return base.GetSize() + 0x2C + 0x04 + 0x04 + 0x18;
    }

    public GUIMaskNode()
    {
        NodeType = GUINodeType.MaskNode;
    }

    public override void Read(SmartBinaryStream bs)
    {
        long basePos = bs.Position;

        base.Read(bs);
        bs.ReadCheckPadding(0x2C);
        MaskAsset = bs.ReadStructPointer<UIAssetReference>(basePos);
        MaskNameUnk = bs.ReadStringPointer(basePos);
        bs.ReadCheckPadding(0x18);
    }

    public override void WriteExtraData(SmartBinaryStream bs, long basePos, ref long lastDataOffset)
    {
        bs.WritePadding(0x2C);
        bs.WriteStructPointer(basePos, MaskAsset, ref lastDataOffset);
        bs.AddStringPointer(MaskNameUnk, basePos);
        bs.WritePadding(0x18);
    }
}
