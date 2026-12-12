 using System.ComponentModel.DataAnnotations;
    using Microsoft.AspNetCore.Http;

    namespace MusicHub.ViewModels;

    public class AdicionarMusicaViewModel
    {
        [Required(ErrorMessage = "O título da música é obrigatório.")]
        public string Titulo { get; set; } = null!;

        [Required(ErrorMessage = "O gênero da música é obrigatório.")]
        public int IdGenero { get; set; }

        [Required(ErrorMessage = "A capa da música é obrigatória.")]
        public IFormFile CapaUrl { get; set; } = null!;

        [Required(ErrorMessage = "A data de lançamento da música é obrigatória.")]
        public DateTime DataLancamento { get; set; }

        [Required(ErrorMessage = "Selecione o artista da música.")]
        [Range(1, int.MaxValue, ErrorMessage = "Selecione o artista da música.")]
        public int IdArtista { get; set; }

        // a duração é lida do próprio arquivo .mp3 no servidor
        [Required(ErrorMessage = "Selecione o arquivo .mp3 da música.")]
        public IFormFile Audio { get; set; } = null!;

        [Required(ErrorMessage = "O ID da música é obrigatório.")]
        public int IdMusica { get; set; }

        [Required(ErrorMessage = "A letra da música é obrigatória.")]
        public string Letra { get; set; } = null!;
    }