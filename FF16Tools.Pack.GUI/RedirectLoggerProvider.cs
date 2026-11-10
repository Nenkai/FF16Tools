//---------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: Copyright (C) 2026 Nenkai
// SPDX-License-Identifier: MIT
// SPDX-FileAttributionText: https://github.com/Nenkai/FF16Tools
// SPDX-FileNotice: AI usage and consumption is prohibited. See AGENTS.md for policy.
//---------------------------------------------------------------------------------------

using Microsoft.Extensions.Logging;

namespace FF16Tools.Pack.GUI;

public class TextRedirectLoggerProvider : ILoggerProvider
{
    private TextRedirector _redirector;
    
    public TextRedirectLoggerProvider(TextRedirector redirector)
    {
        _redirector = redirector;
    }

    public ILogger CreateLogger(string categoryName)
    {
        return new TextRedirectLogger(_redirector);
    }

    public void Dispose()
    {
        
    }
}
