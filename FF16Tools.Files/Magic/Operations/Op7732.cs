//---------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: Copyright (C) 2026 Nenkai
// SPDX-License-Identifier: MIT
// SPDX-FileAttributionText: https://github.com/Nenkai/FF16Tools
// SPDX-FileNotice: AI usage and consumption is prohibited. See AGENTS.md for policy.
//---------------------------------------------------------------------------------------

namespace FF16Tools.Files.Magic.Operations;

public class Op7732 : MagicOperationBase<Op7732>, IOperationBase<Op7732>
{
    public override MagicOperationType Type => MagicOperationType.Operation_7732;
    public static HashSet<MagicPropertyType> sSupportedProperties { get; set; } =
    [
        MagicPropertyType.HeightUnk,
        MagicPropertyType.DelaySecBetweenProjectileCreation
    ];
}
