namespace TerraFormCSharp.Dominio;

public abstract class Alerta
{
    public string Mensagem { get; }
    public DateTime Criado { get; }
    public Coordenada Origem { get; }

    protected Alerta(string mensagem, Coordenada origem)
    {
        Mensagem = mensagem;
        Criado = DateTime.Now;
        Origem = origem;
    }

    public abstract string NivelGravidade();

    public override string ToString() => $"[{NivelGravidade()}] {Origem} - {Mensagem}";
}
