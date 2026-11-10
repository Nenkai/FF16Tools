//---------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: Copyright (C) 2026 Nenkai
// SPDX-License-Identifier: MIT
// SPDX-FileAttributionText: https://github.com/Nenkai/FF16Tools
// SPDX-FileNotice: AI usage and consumption is prohibited. See AGENTS.md for policy.
//---------------------------------------------------------------------------------------

namespace FF16Tools.Files.Magic.Operations;

public class Op3586 : MagicOperationBase<Op3586>, IOperationBase<Op3586>
{
    public override MagicOperationType Type => MagicOperationType.Operation_3586;
    public static HashSet<MagicPropertyType> sSupportedProperties { get; set; } =
    [
        MagicPropertyType.VFX_XYZOffset, 
        MagicPropertyType.Prop_46, 
        MagicPropertyType.ActorEidForProjectileSource, 
        MagicPropertyType.OnFinishedOpGroupId, 
        MagicPropertyType.Prop_110_OpGroupId, 
        MagicPropertyType.Prop_148,
        MagicPropertyType.Prop_2599
    ];
}
