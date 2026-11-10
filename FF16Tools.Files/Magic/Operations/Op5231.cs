//---------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: Copyright (C) 2026 Nenkai
// SPDX-License-Identifier: MIT
// SPDX-FileAttributionText: https://github.com/Nenkai/FF16Tools
// SPDX-FileNotice: AI usage and consumption is prohibited. See AGENTS.md for policy.
//---------------------------------------------------------------------------------------

namespace FF16Tools.Files.Magic.Operations;

public class Op5231 : MagicOperationBase<Op5231>, IOperationBase<Op5231>
{
    public override MagicOperationType Type => MagicOperationType.Operation_5231;
    public static HashSet<MagicPropertyType> sSupportedProperties { get; set; } =
    [
        MagicPropertyType.Prop_5232, 
        MagicPropertyType.Prop_5234, 
        MagicPropertyType.Prop_5235, 
        MagicPropertyType.Prop_5236, 
        MagicPropertyType.Prop_5237,
        MagicPropertyType.Prop_5323
    ];
}
