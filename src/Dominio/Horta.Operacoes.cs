using TerraFormCSharp.Excecoes;

namespace TerraFormCSharp.Dominio;

public partial class Horta
{
    public void AplicarH2O(double quantidade)
    {
        // validacoes
        if (quantidade <= 0)
            throw new ArgumentException("quantidade deve ser positiva", nameof(quantidade));

        if (EstoqueH2O < quantidade)
            throw new EstoqueInsuficienteException("H2O", EstoqueH2O, quantidade);

        // aplicacao
        EstoqueH2O -= quantidade;
        Umidade = Math.Min(100, Umidade + quantidade * 0.8);
        QualidadeSolo = Math.Min(100, QualidadeSolo + 2);
        AtualizadoEm = DateTime.Now;
    }

    public void AplicarNH3(double quantidade)
    {
        if (quantidade <= 0)
            throw new ArgumentException("quantidade deve ser positiva", nameof(quantidade));

        if (EstoqueNH3 < quantidade)
            throw new EstoqueInsuficienteException("NH3", EstoqueNH3, quantidade);

        EstoqueNH3 -= quantidade;
        QualidadeSolo = Math.Min(100, QualidadeSolo + quantidade * 0.5);
        AtualizadoEm = DateTime.Now;
    }

    public void Reabastecer(string composto, double quantidade)
    {
        if (quantidade <= 0)
            throw new ArgumentException("quantidade deve ser positiva", nameof(quantidade));

        switch (composto.ToUpper())
        {
            case "H2O":
                EstoqueH2O = Math.Min(100, EstoqueH2O + quantidade);
                break;
            case "NH3":
                EstoqueNH3 = Math.Min(100, EstoqueNH3 + quantidade);
                break;
            default:
                throw new ArgumentException($"composto desconhecido: {composto}");
        }
        AtualizadoEm = DateTime.Now;
    }
}
