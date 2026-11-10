//---------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: Copyright (C) 2026 Nenkai
// SPDX-License-Identifier: MIT
// SPDX-FileAttributionText: https://github.com/Nenkai/FF16Tools
// SPDX-FileNotice: AI usage and consumption is prohibited. See AGENTS.md for policy.
//---------------------------------------------------------------------------------------

namespace FF16Tools.Files.Magic;

public class MagicEntry : ISerializableStruct
{
    public uint Id { get; set; }
    public MagicOperationGroupList OperationGroupList { get; set; }
    public uint OperationGroupsDataSize { get; set; }

    public void Read(SmartBinaryStream bs)
    {
        long basePos = bs.Position;

        Id = bs.ReadUInt32();
        OperationGroupList = bs.ReadStructPointer<MagicOperationGroupList>(basePos);
        OperationGroupsDataSize = bs.ReadUInt32();
    }

    public void Write(SmartBinaryStream bs)
    {
        long basePos = bs.Position;
        long lastDataPos = bs.GetMarker().LastDataPosition;
        long oldLastDataPos = lastDataPos;

        bs.WriteUInt32(Id);
        bs.WriteStructPointer(basePos, OperationGroupList, ref lastDataPos);
        uint operationsDataSize = (uint)(lastDataPos - oldLastDataPos);
        bs.WriteUInt32(operationsDataSize);

        bs.GetMarker().LastDataPosition = lastDataPos;
    }

    public uint GetSize() => 0x0C;
}
