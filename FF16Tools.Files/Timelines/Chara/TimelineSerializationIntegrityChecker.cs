//---------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: Copyright (C) 2026 Nenkai
// SPDX-License-Identifier: MIT
// SPDX-FileAttributionText: https://github.com/Nenkai/FF16Tools
// SPDX-FileNotice: AI usage and consumption is prohibited. See AGENTS.md for policy.
//---------------------------------------------------------------------------------------

using System.Data;
using System.IO.Hashing;

namespace FF16Tools.Files.Timelines.Chara; 

/// <summary>
/// Used to verify that timelines are written correctly.
/// </summary>
public class TimelineSerializationIntegrityChecker
{
    public static void Check(string charaDir) // Path to chara
    {
        int counter = 0;
        var files = Directory.GetFiles(charaDir, "*.tlb", SearchOption.AllDirectories);
        foreach (var sourceFile in files)
        {
            counter++;
            try
            {
                Console.WriteLine($"({counter}/{files.Length}) Reading " + sourceFile);

                var filee = CharaTimelineFile.Open(sourceFile);
                filee.Write("built.tlb", new TimelineSerializationOptions() { CalculateTotalFrameCount = false });

                if (XxHash3.HashToUInt64(File.ReadAllBytes(sourceFile)) != XxHash3.HashToUInt64(File.ReadAllBytes("built.tlb")))
                {
                    File.Copy(sourceFile, "source.tlb", overwrite: true);
                    throw new DataException("Hash mismatch");
                }
                else
                    Console.WriteLine($"({counter}/{files.Length}) Hash match.");

            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("not yet supported"))
                {
                    Console.WriteLine($"Skipping, not supported - {ex.Message}");
                    continue;
                }
            }
        }
    }
}
