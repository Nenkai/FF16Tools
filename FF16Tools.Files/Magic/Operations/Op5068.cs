//---------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: Copyright (C) 2026 Nenkai
// SPDX-License-Identifier: MIT
// SPDX-FileAttributionText: https://github.com/Nenkai/FF16Tools
// SPDX-FileNotice: AI usage and consumption is prohibited. See AGENTS.md for policy.
//---------------------------------------------------------------------------------------

namespace FF16Tools.Files.Magic.Operations;

public class Op5068 : MagicOperationBase<Op5068>, IOperationBase<Op5068>
{
    public override MagicOperationType Type => MagicOperationType.Operation_5068;
    public static HashSet<MagicPropertyType> sSupportedProperties { get; set; } =
    [
        MagicPropertyType.Prop_3434, 
        MagicPropertyType.Prop_3440, 
        MagicPropertyType.Prop_3441,
        MagicPropertyType.Prop_3608, 
        MagicPropertyType.Prop_3609, 
        MagicPropertyType.Prop_3691, 
        MagicPropertyType.Prop_3962,
        MagicPropertyType.Prop_3963
    ];
}
