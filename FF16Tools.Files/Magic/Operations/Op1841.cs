//---------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: Copyright (C) 2026 Nenkai
// SPDX-License-Identifier: MIT
// SPDX-FileAttributionText: https://github.com/Nenkai/FF16Tools
// SPDX-FileNotice: AI usage and consumption is prohibited. See AGENTS.md for policy.
//---------------------------------------------------------------------------------------

namespace FF16Tools.Files.Magic.Operations;

public class Op1841 : OpOpCameraZoomOutBase<Op1841>, IOperationBase<Op1841>
{
    public override MagicOperationType Type => MagicOperationType.Operation_1841;
    public static HashSet<MagicPropertyType> sSupportedProperties { get; set; } =
        OpCameraZoomOut.sSupportedProperties.Concat([
            MagicPropertyType.Prop_2575_AttackParamId
        ])
        .ToHashSet();
}
