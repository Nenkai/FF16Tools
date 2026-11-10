//---------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: Copyright (C) 2026 Nenkai
// SPDX-License-Identifier: MIT
// SPDX-FileAttributionText: https://github.com/Nenkai/FF16Tools
// SPDX-FileNotice: AI usage and consumption is prohibited. See AGENTS.md for policy.
//---------------------------------------------------------------------------------------

namespace FF16Tools.Files.Magic.Operations;

public class Op189 : MagicOperationBase<Op189>, IOperationBase<Op189>
{
    public override MagicOperationType Type => MagicOperationType.Operation_189;
    public static HashSet<MagicPropertyType> sSupportedProperties { get; set; } =
    [
        MagicPropertyType.Prop_190, 
        MagicPropertyType.Prop_191, 
        MagicPropertyType.Prop_192,
        MagicPropertyType.Prop_193
    ];
}
