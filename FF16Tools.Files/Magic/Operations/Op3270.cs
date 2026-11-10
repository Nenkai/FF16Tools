//---------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: Copyright (C) 2026 Nenkai
// SPDX-License-Identifier: MIT
// SPDX-FileAttributionText: https://github.com/Nenkai/FF16Tools
// SPDX-FileNotice: AI usage and consumption is prohibited. See AGENTS.md for policy.
//---------------------------------------------------------------------------------------

namespace FF16Tools.Files.Magic.Operations;

public class Op3176 : MagicOperationBase<Op3176>, IOperationBase<Op3176>
{
    public override MagicOperationType Type => MagicOperationType.Operation_3070;
    public static HashSet<MagicPropertyType> sSupportedProperties { get; set; } =
    [
        MagicPropertyType.Prop_3176, 
        MagicPropertyType.Prop_4071,
        MagicPropertyType.Prop_7102
    ];
}
