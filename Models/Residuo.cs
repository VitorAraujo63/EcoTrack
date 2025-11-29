namespace EcoTrackAPI.Models
{
    public class Residuo : Recurso
    {
        public string TipoResiduo { get; set; } = string.Empty; // Orgânico, Reciclável

        public Residuo() { }

        public Residuo(string nome, string local, string tipo) : base(nome, local)
        {
            TipoResiduo = tipo;
        }

        public override string GetDetalhesConsumo()
        {
            return $"Medido em Kg (Tipo: {TipoResiduo})";
        }
    }
}