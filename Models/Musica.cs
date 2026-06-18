using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Api_Spotify.Models
{
    public class Musica
    {
        public int Id { get; set; }

        public string Titulo { get; set; } = string.Empty;

        public string Artista { get; set; } = string.Empty;

        public string NomeArquivo { get; set; } = string.Empty;

        public string CaminhoArquivo { get; set; } = string.Empty;

        public void AtualizarDados(string titulo, string artista)
        {
            Titulo = titulo;
            Artista = artista;
        }
    }
}