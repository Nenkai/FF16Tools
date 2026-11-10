//---------------------------------------------------------------------------------------
// SPDX-FileCopyrightText: Copyright (C) 2026 Nenkai
// SPDX-License-Identifier: MIT
// SPDX-FileAttributionText: https://github.com/Nenkai/FF16Tools
// SPDX-FileNotice: AI usage and consumption is prohibited. See AGENTS.md for policy.
//---------------------------------------------------------------------------------------

using FF16Tools.Files.Timelines;
using FF16Tools.Files.Timelines.Chara;
using FF16Tools.Files.Timelines.Elements.Battle;
using FF16Tools.Files.Timelines.Elements.General;

namespace FF16Tools.CLI.Misc;

public class CharaTimelineAttackParamDumper
{
    public static void Dump()
    {
        SortedDictionary<int, string?> names = [];

        string dir = @"<chara folder>";
        foreach (var file in Directory.GetFiles(dir, "*.tlb", SearchOption.AllDirectories))
        {
            try
            {
                var fcut = new CharaTimelineFile();
                fcut.Read(file);

                foreach (var elem in fcut.Timeline!.Elements)
                {
                    if (elem.ElementType == TimelineElementType.kTimelineElem_9)
                    {
                        var type1009 = (TimelineElement_9)elem.DataUnion!;
                        names.TryAdd(type1009.AttackParamId, $"Used by {file[(dir.Length + 1)..]}");
                    }
                    else if (elem.ElementType == TimelineElementType.Attack)
                    {
                        var type1002 = (Attack)elem.DataUnion!;
                        if (names.TryGetValue(type1002.AttackParamId, out string? n) && n != type1002.Name)
                            ;

                        names.TryAdd(type1002.AttackParamId, type1002.Name);

                        if (type1002.Field_0x0C != 0)
                            names.TryAdd(type1002.Field_0x0C, type1002.Name + " (2?)");
                    }
                    else if (elem.ElementType == TimelineElementType.kTimelineElem_1064)
                    {
                        var type1064 = (TimelineElement_1064)elem.DataUnion!;
                        if (names.TryGetValue(type1064.AttackParamId, out string? n) && n != type1064.Name)
                            ;

                        names.TryAdd(type1064.AttackParamId, type1064.Name);
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine($"Could not process file: {e.Message}");
            }
        }

        foreach (var line in names)
        {
            Console.WriteLine($"set_comment|{line.Key}|0||{line.Value}");
        }
    }
}
