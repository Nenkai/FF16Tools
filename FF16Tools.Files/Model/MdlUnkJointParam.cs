//---------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: Copyright (C) 2026 Nenkai
// SPDX-License-Identifier: MIT
// SPDX-FileAttributionText: https://github.com/Nenkai/FF16Tools
// SPDX-FileNotice: AI usage and consumption is prohibited. See AGENTS.md for policy.
//---------------------------------------------------------------------------------------

namespace FF16Tools.Files.Model;

public class MdlUnkJointParam : ISerializableStruct
{
    public float[] a { get; private set; } = new float[7];
    public ushort b { get; set; }
    public ushort c { get; set; }

    public void Read(SmartBinaryStream bs)
    {
        for (int i = 0; i < 7; i++)
            a[i] = bs.ReadSingle();
        b = bs.ReadUInt16();
        c = bs.ReadUInt16();
    }

    public void Write(SmartBinaryStream bs)
    {
        for (int i = 0; i < 7; i++)
            bs.WriteSingle(a[i]);

        bs.WriteUInt16(b);
        bs.WriteUInt16(c);
    }

    public uint GetSize() => 0x20;
}
