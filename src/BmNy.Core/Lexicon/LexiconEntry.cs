namespace BmNy.Core.Lexicon;

public sealed record LexiconEntry(
    string Bokmal,
    string Nynorsk,
    bool IsPhrase = false,
    bool IsPreferredCurrentNorm = true);
