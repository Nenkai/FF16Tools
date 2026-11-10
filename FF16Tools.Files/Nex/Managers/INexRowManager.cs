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

public interface INexRowManager
{
    public void Read(BinaryStream bs);

    public NexRowInfo GetRowInfo(uint key, uint key2 = 0, uint key3 = 0);

    public bool TryGetRowInfo([NotNullWhen(true)] out NexRowInfo? rowInfo, uint key, uint key2 = 0, uint key3 = 0);

    public List<NexRowInfo> GetAllRowInfos();
}
