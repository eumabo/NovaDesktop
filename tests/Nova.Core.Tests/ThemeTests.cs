using Nova.Core;
using Xunit;

public class ThemeTests
{
    [Fact]
    public void Carrega_os_seis_temas()
    {
        var r = ThemeRepository.Load(Path.Combine(AppContext.BaseDirectory, "themes"));
        Assert.Empty(r.Errors);
        Assert.Equal(6, r.Themes.Count);
        Assert.Equal(6, r.Themes.Select(t => t.Id).Distinct().Count());
    }

    [Fact]
    public void Tema_quebrado_vira_erro_sem_derrubar_o_app()
    {
        var root = Directory.CreateTempSubdirectory();
        var theme = root.CreateSubdirectory("ruim");
        File.WriteAllText(Path.Combine(theme.FullName, "theme.json"), "{ quebrado");
        var r = ThemeRepository.Load(root.FullName);
        Assert.Empty(r.Themes);
        Assert.Single(r.Errors);
        root.Delete(true);
    }
}
