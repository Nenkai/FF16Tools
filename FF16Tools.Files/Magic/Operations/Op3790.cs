//---------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: Copyright (C) 2026 Nenkai
// SPDX-License-Identifier: MIT
// SPDX-FileAttributionText: https://github.com/Nenkai/FF16Tools
// SPDX-FileNotice: AI usage and consumption is prohibited. See AGENTS.md for policy.
//---------------------------------------------------------------------------------------

namespace FF16Tools.Files.Magic.Operations;

public class Op3790 : MagicOperationBase<Op3790>, IOperationBase<Op3790>
{
    public override MagicOperationType Type => MagicOperationType.Operation_3790;
    public static HashSet<MagicPropertyType> sSupportedProperties { get; set; } =
    [
        MagicPropertyType.ProjectileSpeedStart, 
        MagicPropertyType.ProjectileNoImpactOpGroupIdCallback, 
        MagicPropertyType.Prop_96_OpGroupId, 
        MagicPropertyType.Prop_105, 
        MagicPropertyType.Prop_1833_OpGroupId, 
        MagicPropertyType.Prop_2593,
        MagicPropertyType.Prop_3440
    ];
}
