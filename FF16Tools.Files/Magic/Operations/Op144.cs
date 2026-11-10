//---------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: Copyright (C) 2026 Nenkai
// SPDX-License-Identifier: MIT
// SPDX-FileAttributionText: https://github.com/Nenkai/FF16Tools
// SPDX-FileNotice: AI usage and consumption is prohibited. See AGENTS.md for policy.
//---------------------------------------------------------------------------------------

namespace FF16Tools.Files.Magic.Operations;

public class Op144 : MagicOperationBase<Op144>, IOperationBase<Op144>
{
    public override MagicOperationType Type => MagicOperationType.Operation_144;
    public static HashSet<MagicPropertyType> sSupportedProperties { get; set; } =
    [
        MagicPropertyType.ProjectileTrackingRotationRate, 
        MagicPropertyType.ProjectileDirectionAngles, 
        MagicPropertyType.ProjectileCreationOpGroupId, 
        MagicPropertyType.Distance, 
        MagicPropertyType.DelaySecBetweenProjectileCreation, 
        MagicPropertyType.NumProjectilesToSpawn, 
        MagicPropertyType.ActorEidForProjectileSource,
        MagicPropertyType.Prop_145
    ];
}
