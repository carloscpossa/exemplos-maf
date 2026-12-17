using System.ComponentModel;

[Description("Dados de cidades, como númerode de habitantes, país e atrações turísticas")]
public record Cidade
{
    [property: Description("Nome da cidade")]
    public string Nome { get; set; }
    
    [property: Description("Número de habitantes ou população da cidade")]
    public string Populacao { get; set; }
    
    [property: Description("Principais atrações turísticas da cidade")]
    public string AtracoesTuristicas { get; set; }
    
    [property: Description("País em que a cidade está localizada")]
    public string Pais { get; set; }

    public override string ToString()
        => $"Nome: {Nome} | População: {Populacao} | Atrações Turísticas: {AtracoesTuristicas} | País: {Pais}";
}