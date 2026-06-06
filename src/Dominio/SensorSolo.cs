namespace TerraFormCSharp.Dominio;

public class SensorSolo : Sensor
{
    public SensorSolo(string id) : base(id) { }

    public override Leitura Ler(Horta horta)
    {
        UltimaLeitura = DateTime.Now;
        var valor = horta.QualidadeSolo;
        return new Leitura(Id, UltimaLeitura, $"qualidade do solo: {valor:F1}%", valor);
    }
}
