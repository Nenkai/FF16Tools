//---------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: Copyright (C) 2026 Nenkai
// SPDX-License-Identifier: MIT
// SPDX-FileAttributionText: https://github.com/Nenkai/FF16Tools
// SPDX-FileNotice: AI usage and consumption is prohibited. See AGENTS.md for policy.
//---------------------------------------------------------------------------------------

namespace FF16Tools.Files.Magic.Operations;

public class Op7771 : MagicOperationBase<Op7771>, IOperationBase<Op7771>
{
    public override MagicOperationType Type => MagicOperationType.Operation_7771;
    public static HashSet<MagicPropertyType> sSupportedProperties { get; set; } =
    [
        MagicPropertyType.ProjectileYOffset, 
        MagicPropertyType.ProjectileMaxDistance, 
        MagicPropertyType.Prop_4101_UnkJitterMaxAngleRadZ,
        MagicPropertyType.Prop_4102
    ];
}
