using EcoTrackAPI.Models;

namespace EcoTrackAPI.Repositories
{
    public interface IRecursoRepository
    {
        List<Recurso> GetAll();
        Recurso? GetById(int id);
        void Add(Recurso recurso);
        void Update(Recurso recurso);
        void Delete(int id);
        void AddLeitura(Leitura leitura);

        List<Leitura> GetLeiturasAltas(double limite);
    }
}