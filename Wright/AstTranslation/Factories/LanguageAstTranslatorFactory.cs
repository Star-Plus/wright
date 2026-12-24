using Wright.AstTranslation.Interfaces;
using Wright.AstTranslation.Translators;
using Wright.AstTranslation.Translators.Cpp;

namespace Wright.AstTranslation.Services;

public class LanguageAstTranslatorFactory : IAstTranslatorFactory<string>
{
    private readonly Dictionary<string, IAstTranslator> _translators = [];
    public IAstTranslator Create(string language)
    {
        IAstTranslator translator;
        if (_translators.TryGetValue(language, out translator))
        {
            return translator;
        }

        throw new KeyNotFoundException("Language is not supported");
    }
}