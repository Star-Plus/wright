using TreeSitter;
using Wright.AstTranslation.Interfaces;
using Wright.Entities;
using Wright.Entities.Features.Class;

namespace Wright.AstTranslation.Translators.Cpp;

public class CppClassNodeTranslator : IAstTranslator
{
    public Entity Translate(Node node)
    {
        using var queryName = new Query(new Language("CPP"), "(class_specifier name: (type_identifier) @class_name)");
        var nameResult = queryName.Execute(node).Captures.First();

        ClassEntity entity = new ClassEntity
        {
            Name = nameResult.Node.Text ?? "An error happened while parsing",
        };

        return entity;
    }
}