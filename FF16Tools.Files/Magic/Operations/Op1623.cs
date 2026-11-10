//---------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: Copyright (C) 2026 Nenkai
// SPDX-License-Identifier: MIT
// SPDX-FileAttributionText: https://github.com/Nenkai/FF16Tools
// SPDX-FileNotice: AI usage and consumption is prohibited. See AGENTS.md for policy.
//---------------------------------------------------------------------------------------

namespace FF16Tools.Files.Magic.Operations;

public class Op1623 : MagicOperationBase<Op1623>, IOperationBase<Op1623>
{
    public override MagicOperationType Type => MagicOperationType.Operation_1623;
    public static HashSet<MagicPropertyType> sSupportedProperties { get; set; } =
    [
        MagicPropertyType.ProjectileSpeedStart, 
        MagicPropertyType.ActorEidForProjectileSource, 
        MagicPropertyType.Prop_1818, 
        MagicPropertyType.Prop_6270, 
        MagicPropertyType.Prop_6271, 
        MagicPropertyType.Prop_6272, 
        MagicPropertyType.Prop_6273, 
        MagicPropertyType.Prop_6274,
        MagicPropertyType.Prop_6275
    ];
}
