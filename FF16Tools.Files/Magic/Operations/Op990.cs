//---------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: Copyright (C) 2026 Nenkai
// SPDX-License-Identifier: MIT
// SPDX-FileAttributionText: https://github.com/Nenkai/FF16Tools
// SPDX-FileNotice: AI usage and consumption is prohibited. See AGENTS.md for policy.
//---------------------------------------------------------------------------------------

namespace FF16Tools.Files.Magic.Operations;

public class Op990 : MagicOperationBase<Op990>, IOperationBase<Op990>
{
    public override MagicOperationType Type => MagicOperationType.Operation_990;
    public static HashSet<MagicPropertyType> sSupportedProperties { get; set; } =
    [
        MagicPropertyType.Prop_104,
        MagicPropertyType.Prop_105, 
        MagicPropertyType.Prop_147, 
        MagicPropertyType.Prop_159, 
        MagicPropertyType.Prop_994,
        MagicPropertyType.Prop_995
    ];
}
