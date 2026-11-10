//---------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: Copyright (C) 2026 Nenkai
// SPDX-License-Identifier: MIT
// SPDX-FileAttributionText: https://github.com/Nenkai/FF16Tools
// SPDX-FileNotice: AI usage and consumption is prohibited. See AGENTS.md for policy.
//---------------------------------------------------------------------------------------

namespace FF16Tools.Files.Magic.Operations;

public class Op3910 : MagicOperationBase<Op3910>, IOperationBase<Op3910>
{
    public override MagicOperationType Type => MagicOperationType.Operation_3910;
    public static HashSet<MagicPropertyType> sSupportedProperties { get; set; } =
    [
        MagicPropertyType.ProjectileCreationOpGroupId, 
        MagicPropertyType.NumProjectilesToSpawn, 
        MagicPropertyType.ProjectileMaxDistance, 
        MagicPropertyType.Prop_3911,
        MagicPropertyType.Prop_3912
    ];
}
