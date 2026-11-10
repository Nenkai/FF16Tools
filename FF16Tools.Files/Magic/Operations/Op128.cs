//---------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: Copyright (C) 2026 Nenkai
// SPDX-License-Identifier: MIT
// SPDX-FileAttributionText: https://github.com/Nenkai/FF16Tools
// SPDX-FileNotice: AI usage and consumption is prohibited. See AGENTS.md for policy.
//---------------------------------------------------------------------------------------

namespace FF16Tools.Files.Magic.Operations;

public class Op128 : MagicOperationBase<Op128>, IOperationBase<Op128>
{
    public override MagicOperationType Type => MagicOperationType.Operation_128;
    public static HashSet<MagicPropertyType> sSupportedProperties { get; set; } =
    [
        MagicPropertyType.ProjectileSpeedStart, 
        MagicPropertyType.ProjectileSpeedIncreaseRate, 
        MagicPropertyType.Prop_15, 
        MagicPropertyType.HeightUnk, 
        MagicPropertyType.Prop_69_TargetType, 
        MagicPropertyType.Prop_129, 
        MagicPropertyType.Prop_130, 
        MagicPropertyType.Prop_131, 
        MagicPropertyType.Prop_132, 
        MagicPropertyType.Prop_3907, 
        MagicPropertyType.Prop_4277, 
        MagicPropertyType.Prop_6723,
        MagicPropertyType.Prop_6781, 
        MagicPropertyType.Prop_6782, 
        MagicPropertyType.Prop_7046,
        MagicPropertyType.Prop_7047
    ];
}
