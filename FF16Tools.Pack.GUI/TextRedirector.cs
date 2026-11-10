//---------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: Copyright (C) 2026 Nenkai
// SPDX-License-Identifier: MIT
// SPDX-FileAttributionText: https://github.com/Nenkai/FF16Tools
// SPDX-FileNotice: AI usage and consumption is prohibited. See AGENTS.md for policy.
//---------------------------------------------------------------------------------------

using System.IO;
using System.Text;

namespace FF16Tools.Pack.GUI;

public class TextRedirector : TextWriter
{
    public string text = "";

    public TextRedirector() { }

    public void Clear() => text = "";

    public override void Write(char value) => text += value;

    public override void Write(string value) => text += value;

    public override Encoding Encoding
    {
        get { return Encoding.ASCII; }
    }
}
