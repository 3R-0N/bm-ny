# BmNy Translator Starter (WPF + C#)

This repository now contains a scalable starter for a Bokmal <-> Nynorsk translator with:

- A WPF desktop UI
- Switchable interface language (English/Norwegian)
- Bidirectional translation direction
- A modular translation core library
- A seed lexicon biased toward modern Nynorsk forms

## Project layout

- `src/BmNy.App.Wpf`: WPF desktop app (MVVM-oriented)
- `src/BmNy.Core`: Translation engine abstractions, lexicon, and translator service

## Run

1. Start app from repository root:
   - `dotnet run`
2. Optional explicit app project launch:
   - `dotnet run --project .\src\BmNy.App.Wpf\BmNy.App.Wpf.csproj`
3. Build solution:
   - `dotnet build BmNyTranslator.sln`

## Modern-norm approach

The seed lexicon is intentionally aimed at current common Nynorsk usage and avoids old-fashioned variants.
The mapping lives in `ModernLexiconProvider`, which is the first place to expand when improving coverage.

## Next scalability steps

1. Move lexicon data from in-memory entries to versioned JSON or database storage.
2. Add a morphological layer for inflection-aware translation.
3. Introduce ambiguity scoring and ranked suggestions per token.
4. Add automated tests for lexical mappings and sentence-level regressions.
5. Add telemetry for unknown words so the lexicon improves from real usage.
