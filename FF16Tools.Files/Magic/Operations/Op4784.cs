//---------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: Copyright (C) 2026 Nenkai
// SPDX-License-Identifier: MIT
// SPDX-FileAttributionText: https://github.com/Nenkai/FF16Tools
// SPDX-FileNotice: AI usage and consumption is prohibited. See AGENTS.md for policy.
//---------------------------------------------------------------------------------------

namespace FF16Tools.Files.Magic.Operations;

public class Op4784 : MagicOperationBase<Op4784>, IOperationBase<Op4784>
{
    public override MagicOperationType Type => MagicOperationType.Operation_4784;
    public static HashSet<MagicPropertyType> sSupportedProperties { get; set; } =
    [
        MagicPropertyType.ProjectileSpeedStart,
        MagicPropertyType.ProjectileSpeedIncreaseRate,
        MagicPropertyType.Prop_24,
        MagicPropertyType.IsManualPlacement,
        MagicPropertyType.CancelOnProjectileEvent,
        MagicPropertyType.ProjectileOnHitAttackParamId,
        MagicPropertyType.Distance,
        MagicPropertyType.DistanceIncreaseRate,
        MagicPropertyType.Projectile1XYZOffset,
        MagicPropertyType.Projectile2XYZOffset,
        MagicPropertyType.NumProjectilesToSpawn,
        MagicPropertyType.Prop_78,
        MagicPropertyType.ActorEidForProjectileSource,
        MagicPropertyType.ActorVFXAudioId,
        MagicPropertyType.OnFinishedOpGroupId,
        MagicPropertyType.Prop_104,
        MagicPropertyType.Prop_105,
        MagicPropertyType.Prop_109,
        MagicPropertyType.Prop_132,
        MagicPropertyType.Prop_148,
        MagicPropertyType.Prop_188,
        MagicPropertyType.Prop_995,
        MagicPropertyType.Prop_2060,
        MagicPropertyType.Prop_3432,
        MagicPropertyType.Prop_3722_EidId,
        MagicPropertyType.CameraFCurveId,
        MagicPropertyType.CameraFCurveId2,
        MagicPropertyType.Prop_4277,
        MagicPropertyType.CameraShakeStart
    ];
}
