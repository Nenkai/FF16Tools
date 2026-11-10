//---------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: Copyright (C) 2026 Nenkai
// SPDX-License-Identifier: MIT
// SPDX-FileAttributionText: https://github.com/Nenkai/FF16Tools
// SPDX-FileNotice: AI usage and consumption is prohibited. See AGENTS.md for policy.
//---------------------------------------------------------------------------------------

namespace FF16Tools.Files.Magic.Operations;

public class Op183 : MagicOperationBase<Op183>, IOperationBase<Op183>
{
    public override MagicOperationType Type => MagicOperationType.Operation_183;
    public static HashSet<MagicPropertyType> sSupportedProperties { get; set; } =
    [
        MagicPropertyType.ProjectileCreationOpGroupId, 
        MagicPropertyType.ActorEidForProjectileSource, 
        MagicPropertyType.Prop_84, 
        MagicPropertyType.Prop_85,
        MagicPropertyType.Prop_186
    ];
}
