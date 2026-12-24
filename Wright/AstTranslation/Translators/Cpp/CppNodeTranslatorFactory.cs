using Wright.AstTranslation.Grammer;
using Wright.AstTranslation.Interfaces;
using Wright.Shared.Enums;

namespace Wright.AstTranslation.Translators.Cpp;

public class CppNodeTranslatorFactory : IAstTranslatorFactory<IdentifierType>
{
    private readonly IGrammerNormalizer _grammerNormalizer;

    public CppNodeTranslatorFactory(IGrammerNormalizer grammerNormalizer)
    {
        _grammerNormalizer = grammerNormalizer;
    }
    public IAstTranslator Create(IdentifierType param)
    {
        return param switch
        {
            IdentifierType.CLASS => new CppClassNodeTranslator(),
            IdentifierType.FUNCTION => new CppFunctionNodeTranslator(),
            _ => null!,
        };
    }
}