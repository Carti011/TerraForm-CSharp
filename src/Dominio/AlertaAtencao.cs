namespace TerraFormCSharp.Dominio;

public class AlertaAtencao : Alerta
{
    public AlertaAtencao(string mensagem, Coordenada origem) : base(mensagem, origem) { }

    public override string NivelGravidade() => "ATENCAO";
}
