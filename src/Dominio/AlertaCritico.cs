namespace TerraFormCSharp.Dominio;

public class AlertaCritico : Alerta
{
    public bool RequerEvacuacao { get; }

    public AlertaCritico(string mensagem, Coordenada origem, bool requerEvacuacao = false)
        : base(mensagem, origem)
    {
        RequerEvacuacao = requerEvacuacao;
    }

    public override string NivelGravidade() => "CRITICO";

    public override string ToString()
    {
        var sufixo = RequerEvacuacao ? " [EVACUAR]" : "";
        return $"[{NivelGravidade()}] {Origem} - {Mensagem}{sufixo}";
    }
}
