using TreeSitter;
using Wright.AstTranslation.Translators.Cpp;
using Wright.Entities.Features.Class;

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

    [Fact]
    public void TranslateWhenClassNodeHasAttributesThenReturnEntityHasAttributes()
    {
        string sourceCode = """
            class Example {
                int sample;
            };
        """;

        Language language = new("CPP");
        Parser parser = new(language);

        var root = parser.Parse(sourceCode);

        var translator = new CppClassNodeTranslator();
        var entity = translator.Translate(root!.RootNode.FirstChild!) as ClassEntity;
        Assert.Equal("Example", entity!.Name);
        Assert.NotEmpty(entity!.Attributes);
        Assert.Equal("sample", entity!.Attributes.First().Name);
        Assert.Equal("int", entity!.Attributes.First().Type);
    }
}