using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Api_Spotify.Dtos
{
    public class CriarMusicaDto
    {
        public string Titulo { get; set; } = string.Empty;

        public string Artista { get; set; } = string.Empty;

        public IFormFile Arquivo { get; set; } = null!;
    }
}