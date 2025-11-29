using EcoTrackAPI.Data;
using EcoTrackAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace EcoTrackAPI.Repositories
{
    public class RecursoRepository : IRecursoRepository
    {
        private readonly AppDbContext _context;

        public RecursoRepository(AppDbContext context)
        {
            _context = context;
        }

        public List<Recurso> GetAll()
        {
            return _context.Recursos.Include(r => r.Leituras).ToList();
        }

        public Recurso? GetById(int id)
        {
            return _context.Recursos.Include(r => r.Leituras).FirstOrDefault(r => r.Id == id);
        }

        public void Add(Recurso recurso)
        {
            _context.Recursos.Add(recurso);
            _context.SaveChanges();
        }

        public void Update(Recurso recurso)
        {
            _context.Recursos.Update(recurso);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var recurso = _context.Recursos.Find(id);
            if (recurso != null)
            {
                _context.Recursos.Remove(recurso);
                _context.SaveChanges();
            }
        }

        public void AddLeitura(Leitura leitura)
        {
            _context.Leituras.Add(leitura);
            _context.SaveChanges();
        }

        public List<Leitura> GetLeiturasAltas(double limite)
        {
            return _context.Leituras
                           .Include(l => l.Recurso)
                           .Where(l => l.Valor > limite)
                           .OrderByDescending(l => l.Valor)
                           .ToList();
        }
    }
}