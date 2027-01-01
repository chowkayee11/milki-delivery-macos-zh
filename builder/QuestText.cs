using System;
using System.Text;
using System.Text.RegularExpressions;

public static class MilkiQuestText
{
    public static string ResolveChoice(string text)
    {
        if (text == null || !text.Contains(@"\n"))
            return MilkiChinese.Translate(text);

        var normalized = text.Replace(@"\n", "\n");
        var translated = MilkiChinese.Translate(normalized);
        return translated == normalized ? text : translated;
    }

    public static string Resolve(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return text;

        var translated = MilkiChinese.Translate(text);
        if (!string.Equals(text, translated, StringComparison.Ordinal))
            return translated;

        var input = text.Trim();
        var progress = Regex.Match(input, @"^(.*?)(\s*\([0-9]+\s*/\s*[0-9]+\))$");
        if (progress.Success)
        {
            var label = progress.Groups[1].Value.TrimEnd();
            translated = MilkiChinese.Translate(label);
            if (!string.Equals(label, translated, StringComparison.Ordinal))
                return translated + progress.Groups[2].Value;
        }

        var output = new StringBuilder();
        var start = 0;
        while (start < input.Length)
        {
            var end = input.Length;
            while (end > start)
            {
                if (end == input.Length || (char.IsWhiteSpace(input[end]) &&
                    ".!?…".IndexOf(input[end - 1]) >= 0))
                {
                    var candidate = input.Substring(start, end - start).TrimEnd();
                    translated = MilkiChinese.Translate(candidate);
                    if (!string.Equals(candidate, translated, StringComparison.Ordinal))
                        break;
                }
                end--;
            }

            if (end == start)
                return text;

            output.Append(translated);
            start = end;
            while (start < input.Length && char.IsWhiteSpace(input[start]))
            {
                if (input[start] == '\r' || input[start] == '\n')
                    output.Append(input[start]);
                start++;
            }
        }

        return output.ToString();
    }
}
