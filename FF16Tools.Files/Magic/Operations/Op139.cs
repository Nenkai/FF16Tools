//---------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: Copyright (C) 2026 Nenkai
// SPDX-License-Identifier: MIT
// SPDX-FileAttributionText: https://github.com/Nenkai/FF16Tools
// SPDX-FileNotice: AI usage and consumption is prohibited. See AGENTS.md for policy.
//---------------------------------------------------------------------------------------

namespace FF16Tools.Files.Magic.Operations;

public class Op139 : Op139Base<Op139>, IOperationBase<Op139>
{
    public override MagicOperationType Type => MagicOperationType.Operation_139;
    public static HashSet<MagicPropertyType> sSupportedProperties { get; set; } = BaseProperties;
}

public abstract class Op139Base<T> : MagicOperationBase<T>
    where T : Op139Base<T>, IOperationBase<T>
{
    protected static HashSet<MagicPropertyType> BaseProperties { get; set; } =
    [
        MagicPropertyType.ProjectileDirectionAngles,
        MagicPropertyType.Distance,
        MagicPropertyType.DistanceIncreaseRate,
        MagicPropertyType.DistanceMax,
        MagicPropertyType.Prop_114,
        MagicPropertyType.Prop_140,
        MagicPropertyType.Prop_3349,
        MagicPropertyType.Prop_4128_UnkTargetType
    ];
}
