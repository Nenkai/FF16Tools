//---------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: Copyright (C) 2026 Nenkai
// SPDX-License-Identifier: MIT
// SPDX-FileAttributionText: https://github.com/Nenkai/FF16Tools
// SPDX-FileNotice: AI usage and consumption is prohibited. See AGENTS.md for policy.
//---------------------------------------------------------------------------------------

namespace FF16Tools.Files.Magic.Operations;

public class Op121 : MagicOperationBase<Op121>, IOperationBase<Op121>
{
    public override MagicOperationType Type => MagicOperationType.Operation_121;
    public static HashSet<MagicPropertyType> sSupportedProperties { get; set; } =
    [
        MagicPropertyType.ProjectileSpeedStart, 
        MagicPropertyType.OnFinishedOpGroupId, 
        MagicPropertyType.Prop_122, 
        MagicPropertyType.Prop_123, 
        MagicPropertyType.Prop_124, 
        MagicPropertyType.Prop_125, 
        MagicPropertyType.Prop_126,
        MagicPropertyType.Prop_127
    ];
}
