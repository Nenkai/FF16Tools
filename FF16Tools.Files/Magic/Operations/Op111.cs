//---------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: Copyright (C) 2026 Nenkai
// SPDX-License-Identifier: MIT
// SPDX-FileAttributionText: https://github.com/Nenkai/FF16Tools
// SPDX-FileNotice: AI usage and consumption is prohibited. See AGENTS.md for policy.
//---------------------------------------------------------------------------------------

namespace FF16Tools.Files.Magic.Operations;

public class Op111 : MagicOperationBase<Op111>, IOperationBase<Op111>
{
    public override MagicOperationType Type => MagicOperationType.Operation_111;
    public static HashSet<MagicPropertyType> sSupportedProperties { get; set; } =
    [
        MagicPropertyType.VFXScale,
        MagicPropertyType.Prop_112, 
        MagicPropertyType.Prop_113, 
        MagicPropertyType.Prop_114,
    ];
}
