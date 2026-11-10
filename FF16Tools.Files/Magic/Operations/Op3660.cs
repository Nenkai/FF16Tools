//---------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: Copyright (C) 2026 Nenkai
// SPDX-License-Identifier: MIT
// SPDX-FileAttributionText: https://github.com/Nenkai/FF16Tools
// SPDX-FileNotice: AI usage and consumption is prohibited. See AGENTS.md for policy.
//---------------------------------------------------------------------------------------

namespace FF16Tools.Files.Magic.Operations;

public class Op3660 : MagicOperationBase<Op3660>, IOperationBase<Op3660>
{
    public override MagicOperationType Type => MagicOperationType.Operation_3660;
    public static HashSet<MagicPropertyType> sSupportedProperties { get; set; } =
    [
        MagicPropertyType.VFX_XYZOffset, 
        MagicPropertyType.DelaySecBetweenProjectileCreation, 
        MagicPropertyType.OnFinishedOpGroupId,
        MagicPropertyType.Prop_2318
    ];
}
