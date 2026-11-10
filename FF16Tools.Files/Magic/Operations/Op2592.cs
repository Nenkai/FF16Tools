//---------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: Copyright (C) 2026 Nenkai
// SPDX-License-Identifier: MIT
// SPDX-FileAttributionText: https://github.com/Nenkai/FF16Tools
// SPDX-FileNotice: AI usage and consumption is prohibited. See AGENTS.md for policy.
//---------------------------------------------------------------------------------------

namespace FF16Tools.Files.Magic.Operations;

public class Op2592 : MagicOperationBase<Op2592>, IOperationBase<Op2592>
{
    public override MagicOperationType Type => MagicOperationType.Operation_2592;
    public static HashSet<MagicPropertyType> sSupportedProperties { get; set; } =
    [
        MagicPropertyType.ProjectileDuration, 
        MagicPropertyType.Distance, 
        MagicPropertyType.DistanceIncreaseRate, 
        MagicPropertyType.OnFinishedOpGroupId,
        MagicPropertyType.Prop_148, 
        MagicPropertyType.Prop_149, 
        MagicPropertyType.Prop_150, 
        MagicPropertyType.Prop_1686,
        MagicPropertyType.Prop_1688,
        MagicPropertyType.Prop_1793
    ];
}
