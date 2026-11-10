//---------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: Copyright (C) 2026 Nenkai
// SPDX-License-Identifier: MIT
// SPDX-FileAttributionText: https://github.com/Nenkai/FF16Tools
// SPDX-FileNotice: AI usage and consumption is prohibited. See AGENTS.md for policy.
//---------------------------------------------------------------------------------------

namespace FF16Tools.Files.Magic.Operations;

public class Op3515 : MagicOperationBase<Op3515>, IOperationBase<Op3515>
{
    public override MagicOperationType Type => MagicOperationType.Operation_3515;
    public static HashSet<MagicPropertyType> sSupportedProperties { get; set; } =
    [
        MagicPropertyType.Prop_3, 
        MagicPropertyType.ProjectileSpeedStart, 
        MagicPropertyType.ProjectileSpeedIncreaseRate, 
        MagicPropertyType.ProjectileSpeedMax, 
        MagicPropertyType.ProjectileYOffset, 
        MagicPropertyType.IsManualPlacement, 
        MagicPropertyType.Prop_122, 
        MagicPropertyType.Prop_123, 
        MagicPropertyType.Prop_2413_UnkRateForProp47, 
        MagicPropertyType.Prop_3903,
        MagicPropertyType.CameraShakeDelay
    ];
}
