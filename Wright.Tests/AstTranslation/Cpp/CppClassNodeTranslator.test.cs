using TreeSitter;
using Wright.AstTranslation.Translators.Cpp;

namespace Wright.Tests.AstTranslation.Cpp;

public class CppClassNodeTranslatorTest
{
    [Fact]
    public void TranslateWhenNodeIsAClassSpecifierThenReturnAClassEntity()
    {
        string sourceCode = """
            class Example {};
        """;

        Language language = new("CPP");
        Parser parser = new(language);

        var root = parser.Parse(sourceCode);

        var translator = new CppClassNodeTranslator();
        var entity = translator.Translate(root!.RootNode.FirstChild!);
        Assert.Equal("Example", entity.Name);
    }
}