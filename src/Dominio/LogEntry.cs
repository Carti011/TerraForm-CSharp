namespace TerraFormCSharp.Dominio;

public class LogEntry
{
    public string Id { get; set; } = string.Empty;
    public DateTime Quando { get; set; }
    public string Tipo { get; set; } = string.Empty;
    public string PlanetaId { get; set; } = string.Empty;
    public string HortaId { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public string? NivelAlerta { get; set; }
}
