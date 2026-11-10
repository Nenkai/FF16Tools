//---------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: Copyright (C) 2026 Nenkai
// SPDX-License-Identifier: MIT
// SPDX-FileAttributionText: https://github.com/Nenkai/FF16Tools
// SPDX-FileNotice: AI usage and consumption is prohibited. See AGENTS.md for policy.
//---------------------------------------------------------------------------------------

namespace FF16Tools.Files.UI.Nodes.Data;

public class GUIReferenceNodeData : GUINodeDataBase
{
    public int Field_0x40 { get; set; }
    public int Field_0x44 { get; set; }
    public int Field_0x48 { get; set; }
    public int Field_0x4C { get; set; }
    public int Field_0x50 { get; set; }
    public int Field_0x54 { get; set; }
    public int Field_0x58 { get; set; }
    public int Field_0x5C { get; set; }
    public int Field_0x60 { get; set; }
    public int Field_0x64 { get; set; }
    public int Field_0x68 { get; set; }
    public int Field_0x6C { get; set; }
    public int Field_0x70 { get; set; }
    public int Field_0x74 { get; set; }
    public int Field_0x78 { get; set; }
    public int Field_0x7C { get; set; }
    public int Field_0x80 { get; set; }
    public int Field_0x84 { get; set; }
    public int Field_0x88 { get; set; }
    public int Field_0x8C { get; set; }

    public override uint GetSize()
    {
        return base.GetSize() + 0x68;
    }

    public override void Read(SmartBinaryStream bs)
    {
        base.Read(bs);
        Field_0x40 = bs.ReadInt32();
        Field_0x44 = bs.ReadInt32();
        Field_0x48 = bs.ReadInt32();
        Field_0x4C = bs.ReadInt32();
        Field_0x50 = bs.ReadInt32();
        Field_0x54 = bs.ReadInt32();
        Field_0x58 = bs.ReadInt32();
        Field_0x5C = bs.ReadInt32();
        Field_0x60 = bs.ReadInt32();
        Field_0x64 = bs.ReadInt32();
        Field_0x68 = bs.ReadInt32();
        Field_0x6C = bs.ReadInt32();
        Field_0x70 = bs.ReadInt32();
        Field_0x74 = bs.ReadInt32();
        Field_0x78 = bs.ReadInt32();
        Field_0x7C = bs.ReadInt32();
        Field_0x80 = bs.ReadInt32();
        Field_0x84 = bs.ReadInt32();
        Field_0x88 = bs.ReadInt32();
        Field_0x8C = bs.ReadInt32();
        bs.ReadCheckPadding(0x18);
    }

    public override void WriteExtraData(SmartBinaryStream bs, long basePos, ref long lastDataOffset)
    {
        bs.WriteInt32(Field_0x40);
        bs.WriteInt32(Field_0x44);
        bs.WriteInt32(Field_0x48);
        bs.WriteInt32(Field_0x4C);
        bs.WriteInt32(Field_0x50);
        bs.WriteInt32(Field_0x54);
        bs.WriteInt32(Field_0x58);
        bs.WriteInt32(Field_0x5C);
        bs.WriteInt32(Field_0x60);
        bs.WriteInt32(Field_0x64);
        bs.WriteInt32(Field_0x68);
        bs.WriteInt32(Field_0x6C);
        bs.WriteInt32(Field_0x70);
        bs.WriteInt32(Field_0x74);
        bs.WriteInt32(Field_0x78);
        bs.WriteInt32(Field_0x7C);
        bs.WriteInt32(Field_0x80);
        bs.WriteInt32(Field_0x84);
        bs.WriteInt32(Field_0x88);
        bs.WriteInt32(Field_0x8C);
        bs.WritePadding(0x18);
    }
}
