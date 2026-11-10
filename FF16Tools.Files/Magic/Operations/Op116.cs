//---------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: Copyright (C) 2026 Nenkai
// SPDX-License-Identifier: MIT
// SPDX-FileAttributionText: https://github.com/Nenkai/FF16Tools
// SPDX-FileNotice: AI usage and consumption is prohibited. See AGENTS.md for policy.
//---------------------------------------------------------------------------------------

namespace FF16Tools.Files.Magic.Operations;

public class Op116 : MagicOperationBase<Op116>, IOperationBase<Op116>
{
    public override MagicOperationType Type => MagicOperationType.Operation_116;
    public static HashSet<MagicPropertyType> sSupportedProperties { get; set; } =
    [
        MagicPropertyType.ProjectileSpeedStart, 
        MagicPropertyType.Prop_93, 
        MagicPropertyType.ProjectileMaxDistance, 
        MagicPropertyType.Prop_118, 
        MagicPropertyType.Prop_119,
        MagicPropertyType.Prop_120
    ];
}
