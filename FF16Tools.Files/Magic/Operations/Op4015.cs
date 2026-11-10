//---------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: Copyright (C) 2026 Nenkai
// SPDX-License-Identifier: MIT
// SPDX-FileAttributionText: https://github.com/Nenkai/FF16Tools
// SPDX-FileNotice: AI usage and consumption is prohibited. See AGENTS.md for policy.
//---------------------------------------------------------------------------------------

namespace FF16Tools.Files.Magic.Operations;

public class Op4015 : MagicOperationBase<Op4015>, IOperationBase<Op4015>
{
    public override MagicOperationType Type => MagicOperationType.Operation_4015;
    public static HashSet<MagicPropertyType> sSupportedProperties { get; set; } =
    [
        MagicPropertyType.ProjectileBindPositionToSourceActor, 
        MagicPropertyType.ProjectileCreationOpGroupId, 
        MagicPropertyType.VFX_XYZOffset, 
        MagicPropertyType.HeightUnk, 
        MagicPropertyType.UnkMax, 
        MagicPropertyType.MultiProjectileRandBoxExtend, 
        MagicPropertyType.Prop_69_TargetType, 
        MagicPropertyType.DelaySecBetweenProjectileCreation, 
        MagicPropertyType.NumProjectilesToSpawn, 
        MagicPropertyType.Prop_93, 
        MagicPropertyType.Prop_114, 
        MagicPropertyType.Prop_1484_UnkJitterMaxAngleRadY, 
        MagicPropertyType.Prop_2430, 
        MagicPropertyType.Prop_3499, 
        MagicPropertyType.Prop_3544_EidId, 
        MagicPropertyType.Prop_3721, 
        MagicPropertyType.Prop_4010_UnkJitterMaxAngleRadX, 
        MagicPropertyType.Prop_4011, 
        MagicPropertyType.Prop_4614, 
        MagicPropertyType.Prop_5120,
        MagicPropertyType.Prop_5904
    ];
}
