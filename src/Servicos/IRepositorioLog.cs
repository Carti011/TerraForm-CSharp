using TerraFormCSharp.Dominio;

namespace TerraFormCSharp.Servicos;

public interface IRepositorioLog
{
    void Salvar(LogEntry entrada);
    IReadOnlyList<LogEntry> ListarTodos();
    IReadOnlyList<LogEntry> ListarPorPeriodo(DateTime inicio, DateTime fim);
    IReadOnlyList<LogEntry> ListarPorHorta(string hortaId);
}
