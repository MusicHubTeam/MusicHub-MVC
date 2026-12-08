using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace MusicHub_MVC.ViewModels;

    public class CriarPlayViewModel
    {
        public string Nome { get; set; } = "Nova Playlist";

        [StringLength(255)]
        public string? Descricao { get; set; }
        public bool RemoverMusica { get; set; }
        public bool Publica { get; set; }

    }