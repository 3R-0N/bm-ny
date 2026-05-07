using BmNy.Core.Lexicon;

namespace BmNy.Core.Abstractions;

public interface ILexiconProvider
{
    IReadOnlyList<LexiconEntry> GetEntries();
}
