namespace TerraFormCSharp.Dominio;

public class Planeta
{
    public string Id { get; }
    public string Nome { get; }
    public double Gravidade { get; }
    public double FatorConsumo => CalculadoraGravidade.CalcularFatorConsumo(Gravidade);

    public Planeta(string id, string nome, double gravidade)
    {
        Id = id;
        Nome = nome;
        Gravidade = gravidade;
    }

    public override string ToString() => $"{Nome} (g={Gravidade:F2}, fator={FatorConsumo:F3})";
}

// classe estatica para calculos gravitacionais
public static class CalculadoraGravidade
{
    private const double GravidadeBase = 0.7;
    private const double FatorEscala = 0.3;

    public static double CalcularFatorConsumo(double gravidade)
    {
        return GravidadeBase + gravidade * FatorEscala;
    }
}
