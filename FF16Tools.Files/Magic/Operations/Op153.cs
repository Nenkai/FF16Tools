//---------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: Copyright (C) 2026 Nenkai
// SPDX-License-Identifier: MIT
// SPDX-FileAttributionText: https://github.com/Nenkai/FF16Tools
// SPDX-FileNotice: AI usage and consumption is prohibited. See AGENTS.md for policy.
//---------------------------------------------------------------------------------------

namespace FF16Tools.Files.Magic.Operations;

public class Op153 : MagicOperationBase<Op153>, IOperationBase<Op153>
{
    public override MagicOperationType Type => MagicOperationType.Operation_153;
    public static HashSet<MagicPropertyType> sSupportedProperties { get; set; } =
    [
        MagicPropertyType.VFX_XYZOffset, 
        MagicPropertyType.MultiProjectileRandUniform, 
        MagicPropertyType.DelaySecBetweenProjectileCreation, 
        MagicPropertyType.NumProjectilesToSpawn, 
        MagicPropertyType.OnFinishedOpGroupId, 
        MagicPropertyType.Prop_2919, 
        MagicPropertyType.Prop_2920,
        MagicPropertyType.Prop_2921
    ];
}
