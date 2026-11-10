//---------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: Copyright (C) 2026 Nenkai
// SPDX-License-Identifier: MIT
// SPDX-FileAttributionText: https://github.com/Nenkai/FF16Tools
// SPDX-FileNotice: AI usage and consumption is prohibited. See AGENTS.md for policy.
//---------------------------------------------------------------------------------------

namespace FF16Tools.Files.Magic.Operations;

public class Op2598 : MagicOperationBase<Op2598>, IOperationBase<Op2598>
{
    public override MagicOperationType Type => MagicOperationType.Operation_2598;
    public static HashSet<MagicPropertyType> sSupportedProperties { get; set; } =
    [
        MagicPropertyType.OnFinishedOpGroupId, 
        MagicPropertyType.Prop_2599,
        MagicPropertyType.Prop_2630
    ];
}
