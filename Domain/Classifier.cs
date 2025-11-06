using System;
using System.Collections.Generic;

namespace ActivityWatcher.Domain;

public class Classifier
{
    private readonly Dictionary<string, string[]> _rules = new()
    {
        ["Trabajo"] = new[]
        {
            "winword","excel","powerpnt","onenote","outlook",
            "teams","slack","discord","notion","obsidian",
            "code","devenv","rider","pycharm","idea64","clion",
            "matlab","octave","rstudio","vmware","vbox",
            "acrobat","zotero","mendeley","drawio"
        },
        ["Juego"] = new[]
        {
            "steam","epicgameslauncher","battle.net","origin","uplay",
            "eldenring","cs2","valorant","fortnite","leagueclient","wow",
            "minecraft","rocketleague","dota2","overwatch"
        },
        ["Ocio"] = new[]
        {
            "spotify","vlc","mpc","photos","gimp","paintdotnet"
        }
    };

    private readonly Dictionary<string, string[]> _titleHints = new()
    {
        ["Trabajo"] = new[] { "jira","confluence","sharepoint","figma","miro","github","gitlab","stack overflow" },
        ["Juego"]   = new[] { "steam","epic","game","launcher" },
        ["Ocio"]    = new[] { "youtube","netflix","twitch","spotify","reddit","x.com","instagram" }
    };

    private readonly HashSet<string> _browsers = new(StringComparer.OrdinalIgnoreCase)
    { "chrome","msedge","firefox","brave","opera","opera_gx" };

    public string Classify(Snapshot s)
    {
        if (!string.IsNullOrEmpty(s.CategoryHint)) return s.CategoryHint!;
        string proc = s.ProcessName;
        string title = s.WindowTitle;

        foreach (var kv in _rules)
            foreach (var p in kv.Value)
                if (proc.Equals(p, StringComparison.OrdinalIgnoreCase))
                    return kv.Key;

        if (_browsers.Contains(proc))
        {
            foreach (var kv in _titleHints)
                foreach (var w in kv.Value)
                    if (title.Contains(w, StringComparison.OrdinalIgnoreCase))
                        return kv.Key;

            return "Ocio";
        }

        foreach (var kv in _titleHints)
            foreach (var w in kv.Value)
                if (title.Contains(w, StringComparison.OrdinalIgnoreCase))
                    return kv.Key;

        return "Ocio";
    }
}
