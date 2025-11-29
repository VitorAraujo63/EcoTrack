using System.Text.Json.Serialization;

namespace EcoTrackAPI.Models
{
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "tipoRecurso")]
    [JsonDerivedType(typeof(Energia), typeDiscriminator: "Energia")]
    [JsonDerivedType(typeof(Agua), typeDiscriminator: "Agua")]
    [JsonDerivedType(typeof(Residuo), typeDiscriminator: "Residuo")]
    public abstract class Recurso
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Localizacao { get; set; } = string.Empty;

       
        public List<Leitura> Leituras { get; set; } = new();

        protected Recurso() { }

        protected Recurso(string nome, string localizacao)
        {
            Nome = nome;
            Localizacao = localizacao;
        }

        public abstract string GetDetalhesConsumo();
    }
}