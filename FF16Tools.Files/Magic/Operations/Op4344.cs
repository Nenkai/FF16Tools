//---------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: Copyright (C) 2026 Nenkai
// SPDX-License-Identifier: MIT
// SPDX-FileAttributionText: https://github.com/Nenkai/FF16Tools
// SPDX-FileNotice: AI usage and consumption is prohibited. See AGENTS.md for policy.
//---------------------------------------------------------------------------------------

namespace FF16Tools.Files.Magic.Operations;

public class Op4344 : MagicOperationBase<Op4344>, IOperationBase<Op4344>
{
    public override MagicOperationType Type => MagicOperationType.Operation_4344;
    public static HashSet<MagicPropertyType> sSupportedProperties { get; set; } =
    [
        MagicPropertyType.ProjectileSpeedStart, 
        MagicPropertyType.ProjectileYOffset, 
        MagicPropertyType.Prop_24, 
        MagicPropertyType.VFX_XYZOffset, 
        MagicPropertyType.Prop_79_UnkAngleRadX, 
        MagicPropertyType.ActorEidForProjectileSource, 
        MagicPropertyType.Prop_132,
        MagicPropertyType.Prop_1432_OpGroupId,
        MagicPropertyType.Prop_1999, 
        MagicPropertyType.Prop_2318, 
        MagicPropertyType.Prop_3078,
        MagicPropertyType.Prop_3606,
        MagicPropertyType.Prop_4277
    ];
}
