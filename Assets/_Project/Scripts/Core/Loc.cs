using System.Collections.Generic;

public static class Loc
{
    private static readonly Dictionary<string, string> En =
        new Dictionary<string, string>
    {
        { "continue", "Continue" },
        { "new_game", "New Game (slot 1)" },
        { "quit", "Quit" },
        { "resume", "Resume" },
        { "settings", "Settings" },
        { "paused", "Paused" },
        { "map", "Map" },
        { "inventory", "Inventory" },
        { "journal", "Journal" },
        { "arabic_test", "Arabic test: The pilgrim climbs from the deepest dark." }
    };

    private static readonly Dictionary<string, string> Ar =
        new Dictionary<string, string>
    {
        { "continue", "متابعة" },
        { "new_game", "لعبة جديدة (خانة 1)" },
        { "quit", "خروج" },
        { "resume", "استئناف" },
        { "settings", "الإعدادات" },
        { "paused", "إيقاف مؤقت" },
        { "map", "الخريطة" },
        { "inventory", "المخزون" },
        { "journal", "اليوميات" },
        { "arabic_test", "اختبار عربي: يصعد الحاج من أعمق الظلام، ومعه 3 قلوب و50 ذكرى." }
    };

    public static bool IsArabic =>
        SettingsService.Current.language == "ar";

    public static string Get(string key)
    {
        Dictionary<string, string> table = IsArabic ? Ar : En;
        return table.TryGetValue(key, out string value) ? value : key;
    }
}