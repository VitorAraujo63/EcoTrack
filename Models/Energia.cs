namespace EcoTrackAPI.Models
{
    public class Energia : Recurso
    {
        public double Voltagem { get; set; }

        public Energia() { }

        public Energia(string nome, string local, double voltagem) : base(nome, local)
        {
            Voltagem = voltagem;
        }

        public override string GetDetalhesConsumo()
        {
            return $"Medido em kWh (Voltagem: {Voltagem}V)";
        }
    }
}