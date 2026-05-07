using System.Text.RegularExpressions;
using BmNy.Core.Abstractions;
using BmNy.Core.Lexicon;
using BmNy.Core.Models;

namespace BmNy.Core.Services;

public sealed class BokmalNynorskTranslator : ITranslatorService
{
    private static readonly Regex WordRegex = new(@"\p{L}+", RegexOptions.Compiled);

    private readonly IReadOnlyDictionary<string, string> _bmToNnPhrases;
    private readonly IReadOnlyDictionary<string, string> _bmToNnWords;
    private readonly IReadOnlyDictionary<string, string> _nnToBmPhrases;
    private readonly IReadOnlyDictionary<string, string> _nnToBmWords;

    public BokmalNynorskTranslator(ILexiconProvider lexiconProvider)
    {
        var entries = lexiconProvider
            .GetEntries()
            .Where(entry => entry.IsPreferredCurrentNorm)
            .ToList();

        _bmToNnPhrases = BuildMap(entries, TranslationDirection.BokmalToNynorsk, phrasesOnly: true);
        _bmToNnWords = BuildMap(entries, TranslationDirection.BokmalToNynorsk, phrasesOnly: false);
        _nnToBmPhrases = BuildMap(entries, TranslationDirection.NynorskToBokmal, phrasesOnly: true);
        _nnToBmWords = BuildMap(entries, TranslationDirection.NynorskToBokmal, phrasesOnly: false);
    }

    public TranslationResult Translate(string sourceText, TranslationDirection direction)
    {
        if (string.IsNullOrWhiteSpace(sourceText))
        {
            return new TranslationResult(
                sourceText ?? string.Empty,
                string.Empty,
                direction,
                Array.Empty<string>(),
                Array.Empty<string>());
        }

        var phraseMap = direction == TranslationDirection.BokmalToNynorsk ? _bmToNnPhrases : _nnToBmPhrases;
        var wordMap = direction == TranslationDirection.BokmalToNynorsk ? _bmToNnWords : _nnToBmWords;

        var translated = ApplyPhraseReplacements(sourceText, phraseMap);

        var unknownWords = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var heuristicChanges = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        translated = WordRegex.Replace(
            translated,
            match => TranslateWord(match.Value, direction, wordMap, unknownWords, heuristicChanges));

        return new TranslationResult(
            sourceText,
            translated,
            direction,
            unknownWords.OrderBy(value => value, StringComparer.OrdinalIgnoreCase).ToArray(),
            heuristicChanges.OrderBy(value => value, StringComparer.OrdinalIgnoreCase).ToArray());
    }

    private static IReadOnlyDictionary<string, string> BuildMap(
        IEnumerable<LexiconEntry> entries,
        TranslationDirection direction,
        bool phrasesOnly)
    {
        var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        foreach (var entry in entries)
        {
            var isPhrase = entry.IsPhrase || entry.Bokmal.Contains(' ') || entry.Nynorsk.Contains(' ');
            if (phrasesOnly != isPhrase)
            {
                continue;
            }

            var source = direction == TranslationDirection.BokmalToNynorsk ? entry.Bokmal : entry.Nynorsk;
            var target = direction == TranslationDirection.BokmalToNynorsk ? entry.Nynorsk : entry.Bokmal;

            if (!map.ContainsKey(source))
            {
                map[source] = target;
            }
        }

        return map;
    }

    private static string ApplyPhraseReplacements(
        string sourceText,
        IReadOnlyDictionary<string, string> phraseMap)
    {
        var translated = sourceText;

        foreach (var pair in phraseMap.OrderByDescending(item => item.Key.Length))
        {
            var pattern = $@"(?<!\p{{L}}){Regex.Escape(pair.Key)}(?!\p{{L}})";
            translated = Regex.Replace(
                translated,
                pattern,
                match => PreserveCase(match.Value, pair.Value),
                RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        }

        return translated;
    }

    private static string TranslateWord(
        string sourceWord,
        TranslationDirection direction,
        IReadOnlyDictionary<string, string> wordMap,
        HashSet<string> unknownWords,
        HashSet<string> heuristicChanges)
    {
        var normalized = sourceWord.ToLowerInvariant();

        if (wordMap.TryGetValue(normalized, out var mapped))
        {
            return PreserveCase(sourceWord, mapped);
        }

        if (TryApplyFallbackRule(normalized, direction, out var fallback))
        {
            heuristicChanges.Add($"{sourceWord}->{PreserveCase(sourceWord, fallback)}");
            return PreserveCase(sourceWord, fallback);
        }

        unknownWords.Add(normalized);
        return sourceWord;
    }

    private static bool TryApplyFallbackRule(
        string sourceWord,
        TranslationDirection direction,
        out string translatedWord)
    {
        translatedWord = string.Empty;

        if (direction == TranslationDirection.BokmalToNynorsk)
        {
            if (sourceWord.Length > 6 && sourceWord.EndsWith("ighet", StringComparison.Ordinal))
            {
                translatedWord = sourceWord[..^5] + "igheit";
                return true;
            }

            if (sourceWord.Length > 5 && sourceWord.EndsWith("het", StringComparison.Ordinal))
            {
                translatedWord = sourceWord[..^3] + "heit";
                return true;
            }

            if (sourceWord.Length > 5 && sourceWord.EndsWith("lig", StringComparison.Ordinal))
            {
                translatedWord = sourceWord[..^3] + "leg";
                return true;
            }
        }
        else
        {
            if (sourceWord.Length > 7 && sourceWord.EndsWith("igheit", StringComparison.Ordinal))
            {
                translatedWord = sourceWord[..^6] + "ighet";
                return true;
            }

            if (sourceWord.Length > 6 && sourceWord.EndsWith("heit", StringComparison.Ordinal))
            {
                translatedWord = sourceWord[..^4] + "het";
                return true;
            }

            if (sourceWord.Length > 5 && sourceWord.EndsWith("leg", StringComparison.Ordinal))
            {
                translatedWord = sourceWord[..^3] + "lig";
                return true;
            }
        }

        return false;
    }

    private static string PreserveCase(string sourceWord, string translatedWord)
    {
        if (string.IsNullOrWhiteSpace(translatedWord))
        {
            return translatedWord;
        }

        if (sourceWord.All(ch => !char.IsLetter(ch) || char.IsUpper(ch)))
        {
            return translatedWord.ToUpperInvariant();
        }

        if (char.IsUpper(sourceWord[0]))
        {
            return char.ToUpperInvariant(translatedWord[0]) + translatedWord[1..];
        }

        return translatedWord;
    }
}
