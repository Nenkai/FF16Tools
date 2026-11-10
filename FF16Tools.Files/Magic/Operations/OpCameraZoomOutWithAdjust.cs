//---------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: Copyright (C) 2026 Nenkai
// SPDX-License-Identifier: MIT
// SPDX-FileAttributionText: https://github.com/Nenkai/FF16Tools
// SPDX-FileNotice: AI usage and consumption is prohibited. See AGENTS.md for policy.
//---------------------------------------------------------------------------------------

namespace FF16Tools.Files.Magic.Operations;

/// <summary>
/// Same as camera zoom out, but an adjustment can be set.
/// </summary>
public class OpCameraZoomOutWithAdjust : OpOpCameraZoomOutBase<OpCameraZoomOutWithAdjust>, IOperationBase<OpCameraZoomOutWithAdjust>
{
    public override MagicOperationType Type => MagicOperationType.Operation_CameraZoomOutWithAdjust;
    public static HashSet<MagicPropertyType> sSupportedProperties { get; set; } =
        OpCameraZoomOut.sSupportedProperties.Concat([
            MagicPropertyType.CameraAdjustParamId,
        ])
        .ToHashSet();
}
