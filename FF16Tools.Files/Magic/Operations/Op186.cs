//---------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: Copyright (C) 2026 Nenkai
// SPDX-License-Identifier: MIT
// SPDX-FileAttributionText: https://github.com/Nenkai/FF16Tools
// SPDX-FileNotice: AI usage and consumption is prohibited. See AGENTS.md for policy.
//---------------------------------------------------------------------------------------

namespace FF16Tools.Files.Magic.Operations;

public class Op186 : MagicOperationBase<Op186>, IOperationBase<Op186>
{
    public override MagicOperationType Type => MagicOperationType.Operation_186;
    public static HashSet<MagicPropertyType> sSupportedProperties { get; set; } =
    [
        MagicPropertyType.Prop_105, 
        MagicPropertyType.ProjectileMaxDistance, 
        MagicPropertyType.Prop_187,
        MagicPropertyType.Prop_188
    ];
}
