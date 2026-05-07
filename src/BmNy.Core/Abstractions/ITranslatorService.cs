using BmNy.Core.Models;

namespace BmNy.Core.Abstractions;

public interface ITranslatorService
{
    TranslationResult Translate(string sourceText, TranslationDirection direction);
}
