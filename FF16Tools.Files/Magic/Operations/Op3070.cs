//---------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: Copyright (C) 2026 Nenkai
// SPDX-License-Identifier: MIT
// SPDX-FileAttributionText: https://github.com/Nenkai/FF16Tools
// SPDX-FileNotice: AI usage and consumption is prohibited. See AGENTS.md for policy.
//---------------------------------------------------------------------------------------

namespace FF16Tools.Files.Magic.Operations;

public class Op3070 : MagicOperationBase<Op3070>, IOperationBase<Op3070>
{
    public override MagicOperationType Type => MagicOperationType.Operation_3070;
    public static HashSet<MagicPropertyType> sSupportedProperties { get; set; } =
    [
        MagicPropertyType.NumProjectilesToSpawn, 
        MagicPropertyType.ProjectileMaxDistance, 
        MagicPropertyType.Prop_3077,
        MagicPropertyType.Prop_3113,
        MagicPropertyType.Prop_3114, 
        MagicPropertyType.Prop_3115, 
        MagicPropertyType.Prop_3116, 
        MagicPropertyType.Prop_3694, 
        MagicPropertyType.Prop_3695,
        MagicPropertyType.Prop_3696
    ];
}
