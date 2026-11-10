//---------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: Copyright (C) 2026 Nenkai
// SPDX-License-Identifier: MIT
// SPDX-FileAttributionText: https://github.com/Nenkai/FF16Tools
// SPDX-FileNotice: AI usage and consumption is prohibited. See AGENTS.md for policy.
//---------------------------------------------------------------------------------------

namespace FF16Tools.Files.Magic.Operations;

public class Op3771 : MagicOperationBase<Op3771>, IOperationBase<Op3771>
{
    public override MagicOperationType Type => MagicOperationType.Operation_3771;
    public static HashSet<MagicPropertyType> sSupportedProperties { get; set; } =
    [
        MagicPropertyType.Prop_3, 
        MagicPropertyType.Prop_4, 
        MagicPropertyType.Prop_5, 
        MagicPropertyType.ProjectileSpeedStart, 
        MagicPropertyType.ProjectileNoImpactOpGroupIdCallback, 
        MagicPropertyType.DelaySecBetweenProjectileCreation, 
        MagicPropertyType.NumProjectilesToSpawn, 
        MagicPropertyType.ProjectileMaxDistance, 
        MagicPropertyType.Prop_3440, 
        MagicPropertyType.Prop_3441, 
        MagicPropertyType.Prop_3608, 
        MagicPropertyType.Prop_6339, 
        MagicPropertyType.Prop_6340, 
        MagicPropertyType.Prop_6471, 
        MagicPropertyType.Prop_6515,
        MagicPropertyType.Prop_6516
    ];
}
