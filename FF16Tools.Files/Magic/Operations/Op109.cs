//---------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: Copyright (C) 2026 Nenkai
// SPDX-License-Identifier: MIT
// SPDX-FileAttributionText: https://github.com/Nenkai/FF16Tools
// SPDX-FileNotice: AI usage and consumption is prohibited. See AGENTS.md for policy.
//---------------------------------------------------------------------------------------

namespace FF16Tools.Files.Magic.Operations;

public class Op109 : MagicOperationBase<Op109>, IOperationBase<Op109>
{
    public override MagicOperationType Type => MagicOperationType.Operation_109;
    public static HashSet<MagicPropertyType> sSupportedProperties { get; set; } =
    [
        MagicPropertyType.Prop_110_OpGroupId, 
        MagicPropertyType.Prop_4402_OpGroupId, 
        MagicPropertyType.OnMovedOpGroupIdCallback,
        MagicPropertyType.Prop_6107_OpGroupId
    ];
}
