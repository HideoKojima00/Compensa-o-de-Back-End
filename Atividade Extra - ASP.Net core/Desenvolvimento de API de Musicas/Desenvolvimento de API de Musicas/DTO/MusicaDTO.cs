using System.ComponentModel.DataAnnotations;

namespace Desenvolvimento_de_API_de_Musicas.DTOs
{
    public class MusicaDTO
    {
        [Required(ErrorMessage = "O nome da música é obrigatório.")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "O artista é obrigatório.")]
        public string Artista { get; set; } = string.Empty;
    }
}