using Desenvolvimento_de_API_de_Musicas.DTOs;
using Desenvolvimento_de_API_de_Musicas.Models;

namespace Desenvolvimento_de_API_de_Musicas.Interfaces
{
    public interface IMusicaRepository
    {
        List<Musica> Listar();

        Musica? BuscarPorId(Guid id);

        Musica Cadastrar(MusicaDTO dto);

        Musica? Atualizar(Guid id, MusicaDTO dto);

        bool Excluir(Guid id);
    }
}