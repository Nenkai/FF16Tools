//---------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: Copyright (C) 2026 Nenkai
// SPDX-License-Identifier: MIT
// SPDX-FileAttributionText: https://github.com/Nenkai/FF16Tools
// SPDX-FileNotice: AI usage and consumption is prohibited. See AGENTS.md for policy.
//---------------------------------------------------------------------------------------

namespace FF16Tools.Files.UI.Assets;

public class UITextureAssetReference : ISerializableStruct
{
    public UIAssetReference AssetReference { get; set; } = new();
    public uint Unk_0x04 { get; set; }
    public uint Unk_0x08 { get; set; }

    public uint GetSize()
    {
        return 0x2C;
    }

    public void Read(SmartBinaryStream bs)
    {
        long basePos = bs.Position;

        AssetReference = bs.ReadStructPointer<UIAssetReference>(basePos);
        Unk_0x04 = bs.ReadUInt32();
        Unk_0x08 = bs.ReadUInt32();
        bs.ReadCheckPadding(0x20);
    }

    public void Write(SmartBinaryStream bs)
    {
        long basePos = bs.Position;
        long lastDataOffset = bs.Position + GetSize();
        bs.WriteStructPointer(basePos, AssetReference, ref lastDataOffset);
        bs.WriteUInt32(Unk_0x04);
        bs.WriteUInt32(Unk_0x08);
        bs.WritePadding(0x20);

        bs.Position = lastDataOffset;
    }
}
