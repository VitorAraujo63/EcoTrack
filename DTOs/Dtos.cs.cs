namespace EcoTrackAPI.DTOs
{
    // DTO para criar Energia
    public record CreateEnergiaDto(string Nome, string Localizacao, double Voltagem);

    // DTO para criar Agua
    public record CreateAguaDto(string Nome, string Localizacao, double Pressao);

    // DTO para registrar leitura
    public record CreateLeituraDto(int RecursoId, double Valor);

    // DTO para atualizar nome (Patch)
    public record UpdateNomeDto(string NovoNome);
}