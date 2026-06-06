namespace TerraFormCSharp.Excecoes;

public class EstoqueInsuficienteException : Exception
{
    public string Composto { get; }
    public double Disponivel { get; }
    public double Solicitado { get; }

    public EstoqueInsuficienteException(string composto, double disponivel, double solicitado)
        : base($"estoque insuficiente de {composto}: disponivel {disponivel:F1}%, solicitado {solicitado:F1}%")
    {
        Composto = composto;
        Disponivel = disponivel;
        Solicitado = solicitado;
    }
}
