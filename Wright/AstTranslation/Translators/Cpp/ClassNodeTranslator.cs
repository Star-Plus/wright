using TreeSitter;
using Wright.AstTranslation.Interfaces;
using Wright.Entities;
using Wright.Entities.Features.Class;

namespace Wright.AstTranslation.Translators.Cpp;

public class CppClassNodeTranslator : IAstTranslator
{
    public Entity Translate(Node node)
    {
        Language language = new("CPP");
        using var queryName = new Query(language, "(class_specifier name: (type_identifier) @class_name)");
        var nameResult = queryName.Execute(node).Captures.First();

        using var queryFields = new Query(language, """
            (field_declaration) @field
        """);

        var captures = queryFields.Execute(node).Captures;

        List<AttributeField> attributeFields = [];

        foreach (var capture in captures)
        {
            Node fieldNode = capture.Node;

            Node? typeNode = fieldNode.GetChildForField("type");
            Node? decleratorNode = fieldNode.GetChildForField("declarator");

            attributeFields.Add(new AttributeField
            {
                Name = decleratorNode?.Text ?? "Unknown",
                Type = typeNode?.Text ?? "Unknown"
            });
        }

        ClassEntity entity = new()
        {
            Name = nameResult.Node.Text ?? "An error happened while parsing",
            Attributes = attributeFields
        };

        return entity;
    }
}