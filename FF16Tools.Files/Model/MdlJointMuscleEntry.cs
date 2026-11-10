//---------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: Copyright (C) 2026 Nenkai
// SPDX-License-Identifier: MIT
// SPDX-FileAttributionText: https://github.com/Nenkai/FF16Tools
// SPDX-FileNotice: AI usage and consumption is prohibited. See AGENTS.md for policy.
//---------------------------------------------------------------------------------------

using System.Numerics;

namespace FF16Tools.Files.Model;

public class MdlJointMuscleEntry : ISerializableStruct
{
    public uint NameOffset { get; set; }
    public float Unknown1 { get; set; }
    public ushort[] IndicesSet1 { get; private set; } = new ushort[4];
    public ushort[] IndicesSet2 { get; private set; } = new ushort[4];
    public float[] WeightsSet1 { get; private set; } = new float[4];
    public float[] WeightsSet2 { get; private set; } = new float[4];

    public Vector3 Unknown2 { get; set; }
    public Vector3 Unknown3 { get; set; }

    public void Read(SmartBinaryStream bs)
    {
        NameOffset = bs.ReadUInt32();
        Unknown1 = bs.ReadSingle();
        for (int i = 0; i < 4; i++)
            IndicesSet1[i] = bs.ReadUInt16();
        for (int i = 0; i < 4; i++)
            IndicesSet2[i] = bs.ReadUInt16();
        for (int i = 0; i < 4; i++)
            WeightsSet1[i] = bs.ReadSingle();
        for (int i = 0; i < 4; i++)
            WeightsSet2[i] = bs.ReadSingle();

        Unknown2 = bs.ReadStructMarshal<Vector3>();
        Unknown3 = bs.ReadStructMarshal<Vector3>();
    }

    public void Write(SmartBinaryStream bs)
    {
        bs.WriteUInt32(NameOffset);
        bs.WriteSingle(Unknown1);

        for (int i = 0; i < 4; i++)
            bs.WriteSingle(IndicesSet1[i]);
        for (int i = 0; i < 4; i++)
            bs.WriteSingle(IndicesSet2[i]);
        for (int i = 0; i < 4; i++)
            bs.WriteSingle(WeightsSet1[i]);
        for (int i = 0; i < 4; i++)
            bs.WriteSingle(WeightsSet2[i]);

        bs.WriteStructMarshal(Unknown2);
        bs.WriteStructMarshal(Unknown2);
    }

    public uint GetSize() => 0x50;
}
