namespace TerraFormCSharp.Excecoes;

public class LeituraInvalidaException : Exception
{
    public string SensorId { get; }

    public LeituraInvalidaException(string sensorId, string motivo)
        : base($"leitura invalida do sensor {sensorId}: {motivo}")
    {
        SensorId = sensorId;
    }
}
