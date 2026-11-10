//---------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: Copyright (C) 2026 Nenkai
// SPDX-License-Identifier: MIT
// SPDX-FileAttributionText: https://github.com/Nenkai/FF16Tools
// SPDX-FileNotice: AI usage and consumption is prohibited. See AGENTS.md for policy.
//---------------------------------------------------------------------------------------

namespace FF16Tools.Files.Magic.Operations;

public class Op7378 : MagicOperationBase<Op7378>, IOperationBase<Op7378>
{
    public override MagicOperationType Type => MagicOperationType.Operation_7378;
    public static HashSet<MagicPropertyType> sSupportedProperties { get; set; } =
    [
        MagicPropertyType.ProjectileCreationOpGroupId, 
        MagicPropertyType.CancelOnProjectileEvent, 
        MagicPropertyType.DelaySecBetweenProjectileCreation, 
        MagicPropertyType.Prop_76, 
        MagicPropertyType.ProjectileMaxDistance, 
        MagicPropertyType.Prop_7379, 
        MagicPropertyType.Prop_7380, 
        MagicPropertyType.Prop_7411,
        MagicPropertyType.Prop_7412
    ];
}
