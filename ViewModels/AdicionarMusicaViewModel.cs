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

        [Required(ErrorMessage = "A duração da música é obrigatória.")]
        public TimeOnly DuracaoSeg { get; set; }

        [Required(ErrorMessage = "O ID da música é obrigatório.")]
        public int IdMusica { get; set; }

        [Required(ErrorMessage = "A letra da música é obrigatória.")]
        public string Letra { get; set; } = null!;
    }