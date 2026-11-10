//---------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: Copyright (C) 2026 Nenkai
// SPDX-License-Identifier: MIT
// SPDX-FileAttributionText: https://github.com/Nenkai/FF16Tools
// SPDX-FileNotice: AI usage and consumption is prohibited. See AGENTS.md for policy.
//---------------------------------------------------------------------------------------

using System.Windows;

namespace FF16Tools.Pack.GUI;

/// <summary>
/// Utility GUI window, that displays redirected outputs from the console.
/// </summary>
public partial class BigTextWindow : Window
{
    private TextRedirector consoleTextRedirect;

    public BigTextWindow(TextRedirector consoleTextRedirect)
    {
        InitializeComponent();

        this.Title = MainWindow.WindowTitle + " (DEBUG OUTPUT)";
        this.consoleTextRedirect = consoleTextRedirect;

        ui_textbox.Text = consoleTextRedirect.text;
    }
}
