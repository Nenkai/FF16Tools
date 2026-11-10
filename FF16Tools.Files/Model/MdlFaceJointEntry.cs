//---------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: Copyright (C) 2026 Nenkai
// SPDX-License-Identifier: MIT
// SPDX-FileAttributionText: https://github.com/Nenkai/FF16Tools
// SPDX-FileNotice: AI usage and consumption is prohibited. See AGENTS.md for policy.
//---------------------------------------------------------------------------------------

namespace FF16Tools.Files.Model;

public class MdlFaceJointEntry : ISerializableStruct
{
    public uint Offset;
    public uint Padding;

    public void Read(SmartBinaryStream bs)
    {
        Offset = bs.ReadUInt32();
        Padding = bs.ReadUInt32();
    }

    public void Write(SmartBinaryStream bs)
    {
        bs.WriteUInt32(Offset);
        bs.WriteUInt32(Padding);
    }

    public uint GetSize() => 0x08;
}
