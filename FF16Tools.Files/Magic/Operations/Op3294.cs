//---------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: Copyright (C) 2026 Nenkai
// SPDX-License-Identifier: MIT
// SPDX-FileAttributionText: https://github.com/Nenkai/FF16Tools
// SPDX-FileNotice: AI usage and consumption is prohibited. See AGENTS.md for policy.
//---------------------------------------------------------------------------------------

namespace FF16Tools.Files.Magic.Operations;

public class Op3294 : MagicOperationBase<Op3294>, IOperationBase<Op3294>
{
    public override MagicOperationType Type => MagicOperationType.Operation_3294;
    public static HashSet<MagicPropertyType> sSupportedProperties { get; set; } =
    [
        MagicPropertyType.ProjectileCreationOpGroupId, 
        MagicPropertyType.VFXScale, 
        MagicPropertyType.VFX_XYZOffset,
        MagicPropertyType.Prop_132
    ];
}
