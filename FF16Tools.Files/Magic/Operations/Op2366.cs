//---------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: Copyright (C) 2026 Nenkai
// SPDX-License-Identifier: MIT
// SPDX-FileAttributionText: https://github.com/Nenkai/FF16Tools
// SPDX-FileNotice: AI usage and consumption is prohibited. See AGENTS.md for policy.
//---------------------------------------------------------------------------------------

namespace FF16Tools.Files.Magic.Operations;

public class Op2366 : MagicOperationBase<Op2366>, IOperationBase<Op2366>
{
    public override MagicOperationType Type => MagicOperationType.Operation_2366;
    public static HashSet<MagicPropertyType> sSupportedProperties { get; set; } =
    [
        MagicPropertyType.ActorEidForProjectileSource, 
        MagicPropertyType.Prop_105, 
        MagicPropertyType.Prop_1341,
        MagicPropertyType.Prop_2367
    ];
}
