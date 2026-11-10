//---------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: Copyright (C) 2026 Nenkai
// SPDX-License-Identifier: MIT
// SPDX-FileAttributionText: https://github.com/Nenkai/FF16Tools
// SPDX-FileNotice: AI usage and consumption is prohibited. See AGENTS.md for policy.
//---------------------------------------------------------------------------------------

using System.Numerics;

namespace FF16Tools.Files.Model;

public class JointEntry : ISerializableStruct
{
    public uint NameOffset { get; set; }
    public Vector3 WorldPosition { get; set; }

    public void Read(SmartBinaryStream bs)
    {
        NameOffset = bs.ReadUInt32();
        WorldPosition = bs.ReadStructMarshal<Vector3>();
    }

    public void Write(SmartBinaryStream bs)
    {
        bs.WriteUInt32(NameOffset);
        bs.WriteStructMarshal(WorldPosition);
    }

    public uint GetSize() => 0x10;
}
