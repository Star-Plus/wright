using Wright.AstTranslation.Grammer;

namespace Wright.AstTranslation.Translators.Cpp;

public class CppTranslator : DynamicAstTranslator
{
    public CppTranslator(CppNodeTranslatorFactory factory, CppGrammerNormalizer normalizer) : base(factory, normalizer)
    {
    }
}