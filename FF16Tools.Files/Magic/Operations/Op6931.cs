//---------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: Copyright (C) 2026 Nenkai
// SPDX-License-Identifier: MIT
// SPDX-FileAttributionText: https://github.com/Nenkai/FF16Tools
// SPDX-FileNotice: AI usage and consumption is prohibited. See AGENTS.md for policy.
//---------------------------------------------------------------------------------------

namespace FF16Tools.Files.Magic.Operations;

public class Op6931 : MagicOperationBase<Op6931>, IOperationBase<Op6931>
{
    public override MagicOperationType Type => MagicOperationType.Operation_6931;
    public static HashSet<MagicPropertyType> sSupportedProperties { get; set; } =
    [
        MagicPropertyType.ProjectileYOffset, 
        MagicPropertyType.Distance, 
        MagicPropertyType.NumProjectilesToSpawn, 
        MagicPropertyType.OnFinishedOpGroupId, 
        MagicPropertyType.Prop_4101_UnkJitterMaxAngleRadZ, 
        MagicPropertyType.Prop_4102,
        MagicPropertyType.Prop_5838
    ];
}
