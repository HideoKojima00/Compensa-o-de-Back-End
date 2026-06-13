using Desenvolvimento_de_API_de_Musicas.DTOs;
using Desenvolvimento_de_API_de_Musicas.Interfaces;
using Desenvolvimento_de_API_de_Musicas.Models;

namespace Desenvolvimento_de_API_de_Musicas.Repositories
{
    public class MusicaRepository : IMusicaRepository
    {
        private readonly MusicasDBContext _context;

        public MusicaRepository(MusicasDBContext context)
        {
            _context = context;
        }

        public List<Musica> Listar()
        {
            return _context.Musicas.ToList();
        }

        public Musica? BuscarPorId(Guid id)
        {
            return _context.Musicas.FirstOrDefault(m => m.IdMusica == id);
        }

        public Musica Cadastrar(MusicaDTO dto)
        {
            Musica musica = new Musica
            {
                IdMusica = Guid.NewGuid(),
                Nome = dto.Nome,
                Artista = dto.Artista
            };

            _context.Musicas.Add(musica);
            _context.SaveChanges();

            return musica;
        }

        public Musica? Atualizar(Guid id, MusicaDTO dto)
        {
            Musica? musica = BuscarPorId(id);

            if (musica == null)
                return null;

            musica.Nome = dto.Nome;
            musica.Artista = dto.Artista;

            _context.SaveChanges();

            return musica;
        }

        public bool Excluir(Guid id)
        {
            Musica? musica = BuscarPorId(id);

            if (musica == null)
                return false;

            _context.Musicas.Remove(musica);
            _context.SaveChanges();

            return true;
        }
    }
}