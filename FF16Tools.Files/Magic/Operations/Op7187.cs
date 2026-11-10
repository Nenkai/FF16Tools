//---------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: Copyright (C) 2026 Nenkai
// SPDX-License-Identifier: MIT
// SPDX-FileAttributionText: https://github.com/Nenkai/FF16Tools
// SPDX-FileNotice: AI usage and consumption is prohibited. See AGENTS.md for policy.
//---------------------------------------------------------------------------------------

namespace FF16Tools.Files.Magic.Operations;

public class Op7292 : MagicOperationBase<Op7292>, IOperationBase<Op7292>
{
    public override MagicOperationType Type => MagicOperationType.Operation_7292;
    public static HashSet<MagicPropertyType> sSupportedProperties { get; set; } =
    [
        MagicPropertyType.Distance, 
        MagicPropertyType.DistanceIncreaseRate, 
        MagicPropertyType.DistanceMax, 
        MagicPropertyType.DelaySecond, 
        MagicPropertyType.Prop_7293, 
        MagicPropertyType.Prop_7294, 
        MagicPropertyType.Prop_7300,
        MagicPropertyType.Prop_7610
    ];
}
