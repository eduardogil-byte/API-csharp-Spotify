using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Api_Spotify.Dtos
{
    public class AtualizarMusicaDto
    {
        public string Titulo { get; set; } = string.Empty;

        public string Artista { get; set; } = string.Empty;
    }
}