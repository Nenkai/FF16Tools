//---------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: Copyright (C) 2026 Nenkai
// SPDX-License-Identifier: MIT
// SPDX-FileAttributionText: https://github.com/Nenkai/FF16Tools
// SPDX-FileNotice: AI usage and consumption is prohibited. See AGENTS.md for policy.
//---------------------------------------------------------------------------------------

namespace FF16Tools.Files.Magic.Operations;

public class Op137 : MagicOperationBase<Op137>, IOperationBase<Op137>
{
    public override MagicOperationType Type => MagicOperationType.Operation_137;
    public static HashSet<MagicPropertyType> sSupportedProperties { get; set; } =
    [
        MagicPropertyType.ProjectileOnHitAttackParamId, 
        MagicPropertyType.Distance,
        MagicPropertyType.ProjectileMaxDistance
    ];
}
