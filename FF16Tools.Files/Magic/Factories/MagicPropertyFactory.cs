//---------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: Copyright (C) 2026 Nenkai
// SPDX-License-Identifier: MIT
// SPDX-FileAttributionText: https://github.com/Nenkai/FF16Tools
// SPDX-FileNotice: AI usage and consumption is prohibited. See AGENTS.md for policy.
//---------------------------------------------------------------------------------------

namespace FF16Tools.Files.Magic.Factories;

public class MagicPropertyFactory
{
    public static MagicOperationProperty? Create(MagicPropertyType propertyType)
    {
        if (!MagicPropertyValueTypeMapping.TypeToValueType.TryGetValue(propertyType, out MagicPropertyValueType valueType))
            return null;

        var prop = new MagicOperationProperty(propertyType);
        prop.Value = valueType switch
        {
            MagicPropertyValueType.OperationGroupId => new MagicPropertyIdValue(),
            MagicPropertyValueType.Int => new MagicPropertyIntValue(),
            MagicPropertyValueType.Float => new MagicPropertyFloatValue(),
            MagicPropertyValueType.Byte => new MagicPropertyByteValue(),
            MagicPropertyValueType.Bool => new MagicPropertyBoolValue(),
            MagicPropertyValueType.Vec3 => new MagicPropertyVec3Value(),
            _ => throw new NotSupportedException($"Property value type '{valueType}' not supported"),
        };
        prop.Data = prop.Value.GetBytes();
        return prop;
    }
}
