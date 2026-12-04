using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace MusicHub_MVC.ViewModels;

    public class EditarPlayViewModel
    {
        public int IdMusica { get; set; }
        
        [StringLength(255)]
        public string Titulo { get; set; }
        public bool RemoverMusica { get; set; }
        public bool AdicionarMusica { get; set; }
        public string? CaminhoFoto { get; set; }
        public IFormFile? Foto { get; set; }
    }