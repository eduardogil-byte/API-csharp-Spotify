using Api_Spotify.Dtos;
using Api_Spotify.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SpotifyApi.Data;

namespace Api_Spotify.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MusicasController : ControllerBase
    {

        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public MusicasController(AppDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            var musicas = await _context.Musicas.ToListAsync();

            return Ok(musicas);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> BuscarPorId(int id)
        {
            var musica = await _context.Musicas.FindAsync(id);

            if (musica == null)
            {
                return NotFound("Música não encontrada.");
            }

            return Ok(musica);
        }

        [HttpPost]

        public async Task<IActionResult> Criar([FromForm] CriarMusicaDto dto)
        {
            if (dto.Arquivo == null || dto.Arquivo.Length == 0)
            {
                return BadRequest("O arquivo da música é obrigatório.");
            }

            var extensao = Path.GetExtension(dto.Arquivo.FileName).ToLower();

            if (extensao != ".mp3" && extensao != ".wav" && extensao != ".m4a" && extensao != ".webm")
            {
                return BadRequest("Formato inválido. Envie apenas arquivos .mp3 ou .wav.");
            }

            var pastaUploads = Path.Combine(_environment.ContentRootPath, "uploads", "musicas");

            if (!Directory.Exists(pastaUploads))
            {
                Directory.CreateDirectory(pastaUploads);
            }

            var nomeArquivo = $"{Guid.NewGuid()}{extensao}";
            var caminhoCompleto = Path.Combine(pastaUploads, nomeArquivo);

            using (var stream = new FileStream(caminhoCompleto, FileMode.Create))
            {
                await dto.Arquivo.CopyToAsync(stream);
            }

            var musica = new Musica
            {
                Titulo = dto.Titulo,
                Artista = dto.Artista,
                NomeArquivo = nomeArquivo,
                CaminhoArquivo = caminhoCompleto
            };

            _context.Musicas.Add(musica);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(BuscarPorId), new { id = musica.Id }, musica);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Atualizar(int id, AtualizarMusicaDto dto)
        {
            var musica = await _context.Musicas.FindAsync(id);

            if (musica == null)
            {
                return NotFound("Música não encontrada.");
            }

            musica.AtualizarDados(dto.Titulo, dto.Artista);

            await _context.SaveChangesAsync();

            return Ok(musica);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Deletar(int id)
        {
            var musica = await _context.Musicas.FindAsync(id);

            if (musica == null)
            {
                return NotFound("Música não encontrada.");
            }

            if (System.IO.File.Exists(musica.CaminhoArquivo))
            {
                System.IO.File.Delete(musica.CaminhoArquivo);
            }

            _context.Musicas.Remove(musica);
            await _context.SaveChangesAsync();

            return Ok("Música deletada com sucesso.");
        }
    }
}