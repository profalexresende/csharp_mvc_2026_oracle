using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PlaylistMusicasMVC.Models
{
    [Table("MUSICAS")]
    public class Musica
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "O título é obrigatório")]
        [StringLength(100)]
        public string Titulo { get; set; } = string.Empty;

        [Required(ErrorMessage = "O artista é obrigatório")]
        [StringLength(100)]
        public string Artista { get; set; } = string.Empty;

        public string? Genero { get; set; }

        [Range(1, 60)]
        public int DuracaoMinutos { get; set; }

        public int Favorita { get; set; }
    }
}
