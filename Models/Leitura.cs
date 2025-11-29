using System.Text.Json.Serialization;

namespace EcoTrackAPI.Models
{
    public class Leitura
    {
        public int Id { get; set; }
        public DateTime DataHora { get; set; } = DateTime.Now;
        public double Valor { get; set; }

        public int RecursoId { get; set; }

        [JsonIgnore]
        public Recurso? Recurso { get; set; }
    }
}