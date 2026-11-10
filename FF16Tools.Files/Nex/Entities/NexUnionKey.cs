//---------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: Copyright (C) 2026 Nenkai
// SPDX-License-Identifier: MIT
// SPDX-FileAttributionText: https://github.com/Nenkai/FF16Tools
// SPDX-FileNotice: AI usage and consumption is prohibited. See AGENTS.md for policy.
//---------------------------------------------------------------------------------------

namespace FF16Tools.Files.Nex.Entities;

/// <summary>
/// DevEnv.Nex.NexSerialization.Nxd.NxdUnionKey32
/// </summary>
public struct NexUnionKey
{
    public int Type { get; set; }
    public int Value { get; set; }
    public string? TypeName { get; set; }

    public NexUnionKey(int type, int id, string? typeName)
    {
        Type = type;
        Value = id;
        TypeName = typeName;
    }

    public static NexUnionKey FromStream(SmartBinaryStream bs)
    {
        var union = new NexUnionKey();
        union.Type = (int)bs.ReadInt16();
        bs.ReadCheckPadding(2);
        union.Value = bs.ReadInt32();
        return union;
    }

    public void Write32(SmartBinaryStream bs)
    {
        bs.WriteUInt16((ushort)Type);
        bs.WritePadding(2);
        bs.WriteInt32(Value);
    }

    public void Write16(SmartBinaryStream bs)
    {
        bs.WriteUInt16((ushort)Type);
        bs.WriteInt16((short)Value);
    }

    public string GetNameOrValue()
        => !string.IsNullOrEmpty(TypeName) ? TypeName : Type.ToString();

    public override string ToString()
    {
        return $"{Type}: {Value}";
    }
}
