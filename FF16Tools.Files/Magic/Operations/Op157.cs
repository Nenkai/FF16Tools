//---------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: Copyright (C) 2026 Nenkai
// SPDX-License-Identifier: MIT
// SPDX-FileAttributionText: https://github.com/Nenkai/FF16Tools
// SPDX-FileNotice: AI usage and consumption is prohibited. See AGENTS.md for policy.
//---------------------------------------------------------------------------------------

namespace FF16Tools.Files.Magic.Operations;

public class Op157 : MagicOperationBase<Op157>, IOperationBase<Op157>
{
    public override MagicOperationType Type => MagicOperationType.Operation_157;
    public static HashSet<MagicPropertyType> sSupportedProperties { get; set; } =
    [
        MagicPropertyType.ProjectileSpeedStart, 
        MagicPropertyType.ActorEidForProjectileSource, 
        MagicPropertyType.Prop_147, 
        MagicPropertyType.Prop_148, 
        MagicPropertyType.Prop_149, 
        MagicPropertyType.Prop_158,
        MagicPropertyType.Prop_159
    ];
}
