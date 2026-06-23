using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace TaiwuStory.HistoryProbe
{
    internal sealed class CleanHistoryText
    {
        public CleanHistoryText(string text, IReadOnlyList<int> referencedCharacterIds)
        {
            Text = text;
            ReferencedCharacterIds = referencedCharacterIds;
        }

        public string Text { get; }
        public IReadOnlyList<int> ReferencedCharacterIds { get; }
    }

    internal static class HistoryTextCleaner
    {
        private static readonly Regex CharacterLink = new Regex(
            @"<link\s*=\s*[\""']?character_(\d+)[\""']?\s*>",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);
        private static readonly Regex DisplayTag = new Regex(
            @"</?[a-zA-Z][^>]*>",
            RegexOptions.Compiled);

        public static CleanHistoryText Clean(string source)
        {
            string value = source ?? string.Empty;
            var ids = CharacterLink.Matches(value)
                .Cast<Match>()
                .Select(match => int.Parse(match.Groups[1].Value))
                .Distinct()
                .ToArray();
            string text = DisplayTag.Replace(value, string.Empty).Trim();
            return new CleanHistoryText(text, ids);
        }
    }
}
