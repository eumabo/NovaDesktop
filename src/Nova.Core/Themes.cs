using System.Text.Json;
using System.Text.RegularExpressions;

namespace Nova.Core;

public sealed record Theme(string Id, string Name, string Description, string Accent,
    string Background, string Surface, string Mode, int Order);

public sealed record ThemeLoadResult(IReadOnlyList<Theme> Themes, IReadOnlyList<string> Errors);

public static class ThemeRepository
{
    static readonly JsonSerializerOptions Options = new() { PropertyNameCaseInsensitive = true };

    public static ThemeLoadResult Load(string root)
    {
        var themes = new List<Theme>();
        var errors = new List<string>();
        if (!Directory.Exists(root))
            return new(themes, [$"Pasta de temas não encontrada: {root}"]);

        foreach (var dir in Directory.GetDirectories(root))
        {
            try
            {
                var json = File.ReadAllText(Path.Combine(dir, "theme.json"));
                var theme = JsonSerializer.Deserialize<Theme>(json, Options);
                if (theme is not null && IsValid(theme)) themes.Add(theme);
                else errors.Add($"Tema inválido: {Path.GetFileName(dir)}");
            }
            catch (Exception e) when (e is IOException or JsonException or UnauthorizedAccessException)
            {
                errors.Add($"Não foi possível ler {Path.GetFileName(dir)}: {e.Message}");
            }
        }
        return new(themes.OrderBy(t => t.Order).ThenBy(t => t.Name).ToList(), errors);
    }

    static bool IsValid(Theme t) =>
        !string.IsNullOrWhiteSpace(t.Id) && !string.IsNullOrWhiteSpace(t.Name)
        && t.Mode is "dark" or "light"
        && new[] { t.Accent, t.Background, t.Surface }
            .All(c => c is not null && Regex.IsMatch(c, "^#[0-9A-Fa-f]{6}$"));
}
