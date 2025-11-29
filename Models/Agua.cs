namespace EcoTrackAPI.Models
{
    public class Agua : Recurso
    {
        public double Pressao { get; set; }

        public Agua() { }

        public Agua(string nome, string local, double pressao) : base(nome, local)
        {
            Pressao = pressao;
        }

        public override string GetDetalhesConsumo()
        {
            return $"Medido em m³ (Pressão: {Pressao} bar)";
        }
    }
}