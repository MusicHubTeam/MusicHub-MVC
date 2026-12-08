using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace MusicHub_MVC.ViewModels;

    public class CurtirMusicaViewModel
    {
        public int IdMusica { get; set; }
        public int IdFav { get; set; }
        public DateTime DataCurtida { get; set; }
    }