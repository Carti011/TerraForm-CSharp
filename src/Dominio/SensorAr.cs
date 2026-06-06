namespace TerraFormCSharp.Dominio;

public class SensorAr : Sensor
{
    public SensorAr(string id) : base(id) { }

    public override Leitura Ler(Horta horta)
    {
        UltimaLeitura = DateTime.Now;
        var valor = horta.NivelO2;
        return new Leitura(Id, UltimaLeitura, $"O2 na atmosfera: {valor:F2}%", valor);
    }
}
