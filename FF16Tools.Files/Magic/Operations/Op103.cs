//---------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: Copyright (C) 2026 Nenkai
// SPDX-License-Identifier: MIT
// SPDX-FileAttributionText: https://github.com/Nenkai/FF16Tools
// SPDX-FileNotice: AI usage and consumption is prohibited. See AGENTS.md for policy.
//---------------------------------------------------------------------------------------

namespace FF16Tools.Files.Magic.Operations;

public class Op103 : MagicOperationBase<Op103>, IOperationBase<Op103>
{
    public override MagicOperationType Type => MagicOperationType.Operation_103;
    public static HashSet<MagicPropertyType> sSupportedProperties { get; set; } =
    [
        MagicPropertyType.ProjectileOnHitAttackParamId, 
        MagicPropertyType.Distance, 
        MagicPropertyType.Prop_105, 
        MagicPropertyType.Prop_106,
        MagicPropertyType.Prop_107
    ];
}
