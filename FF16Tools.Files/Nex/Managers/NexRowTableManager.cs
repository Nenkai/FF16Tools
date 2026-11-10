//---------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: Copyright (C) 2026 Nenkai
// SPDX-License-Identifier: MIT
// SPDX-FileAttributionText: https://github.com/Nenkai/FF16Tools
// SPDX-FileNotice: AI usage and consumption is prohibited. See AGENTS.md for policy.
//---------------------------------------------------------------------------------------

using FF16Tools.Files.Nex.Entities;
using Syroot.BinaryData;

using System.Diagnostics.CodeAnalysis;


namespace FF16Tools.Files.Nex.Managers;

public class NexRowTableManager : INexRowManager
{
    // Row length can be variable. See: battlehudgroup
    public Dictionary<uint, NexRowInfo> _rows { get; set; } = [];

    public void Read(BinaryStream bs)
    {
        uint rowInfosOffset = bs.ReadUInt32();
        uint numRows = bs.ReadUInt32();

        List<(uint RowId, int RowDataOffset)> rowInfos = [];
        for (int i = 0; i < numRows; i++)
        {
            bs.Position = rowInfosOffset + i * 0x08;

            long currentPos = bs.Position;
            uint rowId = bs.ReadUInt32();
            uint rowDataOffsetRelative = bs.ReadUInt32();

            rowInfos.Add((rowId, (int)(currentPos + rowDataOffsetRelative)));
        }

        for (int i = 0; i < numRows; i++)
        {
            bs.Position = rowInfos[i].RowDataOffset;
            _rows.Add(rowInfos[i].RowId, new NexRowInfo(rowInfos[i].RowId) { RowDataOffset = rowInfos[i].RowDataOffset });
        }
    }

    public NexRowInfo GetRowInfo(uint key, uint key2 = 0, uint key3 = 0)
    {
        if (!_rows.TryGetValue(key, out NexRowInfo? rowInfo))
            throw new Exception($"Row id {key} was not found.");

        return rowInfo;
    }

    public bool TryGetRowInfo([NotNullWhen(true)] out NexRowInfo? rowInfo, uint key, uint key2 = 0, uint key3 = 0)
    {
        if (!_rows.TryGetValue(key, out rowInfo))
            return false;

        return true;
    }


    public List<NexRowInfo> GetAllRowInfos()
    {
        return _rows.Values.ToList();
    }
}
