//---------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: Copyright (C) 2026 Nenkai
// SPDX-License-Identifier: MIT
// SPDX-FileAttributionText: https://github.com/Nenkai/FF16Tools
// SPDX-FileNotice: AI usage and consumption is prohibited. See AGENTS.md for policy.
//---------------------------------------------------------------------------------------

namespace FF16Tools.Pack;

/// <summary>
/// FF16 Pack file. (Disposable object)
/// </summary>
public class FF16UnpackOptions
{
    /// <summary>
    /// If not null, only files that match this filter will be unpacked.
    /// </summary>
    public string? Filter { get; set; }

    /// <summary>
    /// Whether to include a .path file.
    /// </summary>
    public bool IncludePathFile { get; set; } = true;
}
