//---------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: Copyright (C) 2026 Nenkai
// SPDX-License-Identifier: MIT
// SPDX-FileAttributionText: https://github.com/Nenkai/FF16Tools
// SPDX-FileNotice: AI usage and consumption is prohibited. See AGENTS.md for policy.
//---------------------------------------------------------------------------------------

namespace FF16Tools.Files.Magic.Operations;

public class Op108 : MagicOperationBase<Op108>, IOperationBase<Op108>
{
    public override MagicOperationType Type => MagicOperationType.Operation_108;
    public static HashSet<MagicPropertyType> sSupportedProperties { get; set; } =
    [
        // All default to 0
        MagicPropertyType.Prop_3, 
        MagicPropertyType.Prop_6, 
        MagicPropertyType.ProjectileSpeedStart, 
        MagicPropertyType.ProjectileSpeedIncreaseRate,
        MagicPropertyType.ProjectileSpeedMax,
        MagicPropertyType.HeightUnk,
    ];
}
