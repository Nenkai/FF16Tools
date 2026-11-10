//---------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: Copyright (C) 2026 Nenkai
// SPDX-License-Identifier: MIT
// SPDX-FileAttributionText: https://github.com/Nenkai/FF16Tools
// SPDX-FileNotice: AI usage and consumption is prohibited. See AGENTS.md for policy.
//---------------------------------------------------------------------------------------

using System.Numerics;

namespace FF16Tools.Files.Model;

public class MdlJointBounding : ISerializableStruct
{
    public Vector3 BoundingMin;
    public Vector3 BoundingMax;
    public float Unknown1;
    public float Unknown2;

    public void Read(SmartBinaryStream bs)
    {
        BoundingMin = bs.ReadStructMarshal<Vector3>();
        BoundingMax = bs.ReadStructMarshal<Vector3>();
        Unknown1 = bs.ReadSingle();
        Unknown2 = bs.ReadSingle();
    }

    public void Write(SmartBinaryStream bs)
    {
        bs.WriteStructMarshal(BoundingMin);
        bs.WriteStructMarshal(BoundingMax);
        bs.WriteSingle(Unknown1);
        bs.WriteSingle(Unknown2);
    }

    public uint GetSize() => 0x20;
}
