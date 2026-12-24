using Wright.Shared.Enums;

namespace Wright.AstTranslation.Grammer;

public sealed class CppGrammerNormalizer : LookupGrammerNormalizer
{
    private readonly IReadOnlyDictionary<string, IdentifierType> _table =
        new Dictionary<string, IdentifierType>(StringComparer.Ordinal)
        {
            ["class_specifier"] = IdentifierType.CLASS,
            ["struct_specifier"] = IdentifierType.CLASS,
            ["union_specifier"] = IdentifierType.CLASS,
            ["function_defintion"] = IdentifierType.FUNCTION,
            ["lambda_expression"] = IdentifierType.FUNCTION,
        };

    private readonly Dictionary<IdentifierType, List<string>> _itable = [];

    public CppGrammerNormalizer()
    {
        var values = _table.Values;

        foreach (var value in values)
        {
            _itable.Add(value, []);
        }

        foreach (var key in _table.Keys)
        {
            _itable[_table[key]].Add(key);
        }
    }

    protected override IReadOnlyDictionary<string, IdentifierType> LookupTable => _table;
}
