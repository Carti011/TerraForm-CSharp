namespace TerraFormCSharp.Dominio;

// struct para identificar localizacao de uma horta
public readonly struct Coordenada
{
    public string PlanetaId { get; }
    public string HortaId { get; }

    public Coordenada(string planetaId, string hortaId)
    {
        PlanetaId = planetaId;
        HortaId = hortaId;
    }

    public override string ToString() => $"{PlanetaId}/{HortaId}";
}
