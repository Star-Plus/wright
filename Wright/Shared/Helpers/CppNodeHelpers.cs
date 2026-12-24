using System.Text.RegularExpressions;
using TreeSitter;

namespace Wright.Shared.Helpers;

internal static class CppNodeHelpers
{
    private static readonly HashSet<string> DeclaratorTypes =
    [
        "identifier", "field_identifier",
        "pointer_declarator", "reference_declarator", "array_declarator",
        "function_declarator", "parenthesized_declarator", "attributed_declarator",
        "variadic_declarator",
        "abstract_pointer_declarator", "abstract_reference_declarator",
        "abstract_array_declarator", "abstract_function_declarator",
        "abstract_parenthesized_declarator",
    ];

    // Named children that appear before the declarator but aren't part of the type
    private static readonly HashSet<string> NonTypeNodes =
    [
        "storage_class_specifier", "attribute_specifier", "attribute_declaration",
        "virtual_function_specifier", "explicit_function_specifier", "comment",
    ];

    /// <summary>
    /// Splits a field_declaration / parameter_declaration into its type text
    /// (qualifiers + type) and its declarators, skipping default values.
    /// </summary>
    public static (string Type, List<Node> Declarators) SplitTypeAndDeclarators(Node decl)
    {
        var typeParts = new List<string>();
        var declarators = new List<Node>();
        var skipNext = false;

        foreach (var child in decl.Children)
        {
            if (skipNext) { skipNext = false; continue; }          // value after '='
            if (child.Type == "=") { skipNext = true; continue; }

            if (DeclaratorTypes.Contains(child.Type))
                declarators.Add(child);
            else if (declarators.Count == 0
                     && char.IsLetter(child.Type[0])                // drops ';' ',' etc.
                     && !NonTypeNodes.Contains(child.Type))
                typeParts.Add(child.Text);
        }

        return (string.Join(' ', typeParts), declarators);
    }

    /// <summary>Name and full type (with *, &amp;, [N], ... re-attached) for one declarator.</summary>
    public static (string Name, string Type) Describe(string baseType, Node declarator)
    {
        var name = FindName(declarator)?.Text ?? "";
        var decoration = declarator.Text;

        if (name.Length > 0)
            decoration = new Regex($@"\b{Regex.Escape(name)}\b").Replace(decoration, "", 1);

        decoration = Regex.Replace(decoration, @"\s+", "");
        return (name, baseType + decoration);
    }

    public static Node? FindName(Node node)
    {
        if (node.Type is "identifier" or "field_identifier") return node;

        foreach (var child in node.Children)
        {
            var found = FindName(child);
            if (found is not null) return found;
        }

        return null;
    }

    /// <summary>True for method prototypes (int f();), false for data members, incl. function pointers.</summary>
    public static bool IsMethodDeclarator(Node declarator)
    {
        var current = declarator;

        while (current.Type is "pointer_declarator" or "reference_declarator")
            current = current.Children.Last(c => DeclaratorTypes.Contains(c.Type));

        if (current.Type != "function_declarator") return false;

        var inner = current.Children.FirstOrDefault();
        return inner is not null && inner.Type != "parenthesized_declarator";
    }
}