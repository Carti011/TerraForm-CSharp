namespace TerraFormCSharp.Dominio;

// partial class - estado e construtor neste arquivo, operacoes em Horta.Operacoes.cs
public partial class Horta
{
    public string Id { get; }
    public string Nome { get; }
    public string PlanetaId { get; }
    public string Especie { get; private set; }

    public double QualidadeSolo { get; private set; }
    public double NivelO2 { get; private set; }
    public double Umidade { get; private set; }
    public double EstoqueH2O { get; private set; }
    public double EstoqueNH3 { get; private set; }

    public DateTime CriadoEm { get; }
    public DateTime AtualizadoEm { get; private set; }

    public Coordenada Localizacao => new Coordenada(PlanetaId, Id);

    public Horta(
        string id,
        string nome,
        string planetaId,
        string especie,
        double qualidadeSolo,
        double nivelO2,
        double umidade,
        double estoqueH2O = 100,
        double estoqueNH3 = 100)
    {
        Id = id;
        Nome = nome;
        PlanetaId = planetaId;
        Especie = especie;
        QualidadeSolo = qualidadeSolo;
        NivelO2 = nivelO2;
        Umidade = umidade;
        EstoqueH2O = estoqueH2O;
        EstoqueNH3 = estoqueNH3;
        CriadoEm = DateTime.Now;
        AtualizadoEm = CriadoEm;
    }
}
