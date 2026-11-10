//---------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: Copyright (C) 2026 Nenkai
// SPDX-License-Identifier: MIT
// SPDX-FileAttributionText: https://github.com/Nenkai/FF16Tools
// SPDX-FileNotice: AI usage and consumption is prohibited. See AGENTS.md for policy.
//---------------------------------------------------------------------------------------

namespace FF16Tools.Files.Magic.Operations;

public class OpCreateTrap : OpSetupProjectileLifetimeBase<OpCreateTrap>, IOperationBase<OpCreateTrap>
{
    public override MagicOperationType Type => MagicOperationType.Operation_6460_CreateTrap;
    public static HashSet<MagicPropertyType> sSupportedProperties { get; set; } =
        OpSetupProjectileLifetime.sSupportedProperties.Concat([
            MagicPropertyType.Prop_6459
        ])
        .ToHashSet();

}
