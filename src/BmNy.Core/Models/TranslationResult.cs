namespace BmNy.Core.Models;

public sealed record TranslationResult(
    string SourceText,
    string TargetText,
    TranslationDirection Direction,
    IReadOnlyList<string> UnmappedWords,
    IReadOnlyList<string> HeuristicChanges);
