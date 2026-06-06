using System.Text.Json;
using TerraFormCSharp.Dominio;

namespace TerraFormCSharp.Servicos;

public class RepositorioLogJson : IRepositorioLog
{
    private readonly string caminho;
    private readonly JsonSerializerOptions opcoes;

    public RepositorioLogJson(string caminho)
    {
        this.caminho = caminho;
        opcoes = new JsonSerializerOptions { WriteIndented = true };

        // garantir diretorio
        var dir = Path.GetDirectoryName(caminho);
        if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
        {
            Directory.CreateDirectory(dir);
        }
    }

    public void Salvar(LogEntry entrada)
    {
        try
        {
            var existentes = CarregarTudo();
            existentes.Add(entrada);
            File.WriteAllText(caminho, JsonSerializer.Serialize(existentes, opcoes));
        }
        catch (IOException ex)
        {
            throw new InvalidOperationException($"falha ao gravar log em {caminho}", ex);
        }
    }

    public IReadOnlyList<LogEntry> ListarTodos() => CarregarTudo();

    public IReadOnlyList<LogEntry> ListarPorPeriodo(DateTime inicio, DateTime fim) =>
        CarregarTudo().Where(l => l.Quando >= inicio && l.Quando <= fim).ToList();

    public IReadOnlyList<LogEntry> ListarPorHorta(string hortaId) =>
        CarregarTudo().Where(l => l.HortaId == hortaId).ToList();

    private List<LogEntry> CarregarTudo()
    {
        if (!File.Exists(caminho)) return new List<LogEntry>();

        try
        {
            var json = File.ReadAllText(caminho);
            return JsonSerializer.Deserialize<List<LogEntry>>(json) ?? new List<LogEntry>();
        }
        catch (JsonException)
        {
            // arquivo corrompido, recomeca limpo
            return new List<LogEntry>();
        }
    }
}
