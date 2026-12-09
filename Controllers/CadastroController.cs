using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Musichub_MVC.Data;
using Musichub_MVC.Models;
using Musichub_MVC.ViewModels;

namespace Musichub_MVC.Controllers
{
    public class CadastroController : Controller
    {
        // Limites de upload
        private const long TamanhoMaxAudio = 20 * 1024 * 1024;       // 20 MB
        private const long TamanhoMaxCapa = 5 * 1024 * 1024;         // 5 MB
        private const long TamanhoMaxRequisicao = 26 * 1024 * 1024;  // áudio + capa + campos do form

        // Imagem usada quando a capa não é enviada (coloque o arquivo em wwwroot/imgs)
        private const string CapaPadrao = "~/imgs/music_hub_icone.png";

        private static readonly string[] ExtensoesAudio = { ".mp3", ".wav", ".ogg", ".m4a", ".flac" };
        private static readonly string[] ExtensoesCapa = { ".jpg", ".jpeg", ".png", ".webp" };

        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;
        private readonly ILogger<CadastroController> _logger;

        public CadastroController(AppDbContext context, IWebHostEnvironment env, ILogger<CadastroController> logger)
        {
            _context = context;
            _env = env;
            _logger = logger;
        }

        // GET: /Cadastro
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var model = new CadastrarMusicaViewModel();
            await PreencherListasAsync(model);

            return View(model);
        }

        // POST: /Cadastro
        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequestSizeLimit(TamanhoMaxRequisicao)]
        [RequestFormLimits(MultipartBodyLengthLimit = TamanhoMaxRequisicao)]
        public async Task<IActionResult> Index(CadastrarMusicaViewModel model)
        {
            // Campos vazios chegam como null, por isso o "?? string.Empty"
            var nomeMusica = (model.NomeMusica ?? string.Empty).Trim();
            var nomeAlbum = (model.Album ?? string.Empty).Trim();
            var nomeArtista = (model.NomeArtista ?? string.Empty).Trim();

            // ---------- Artista (procurado pelo nome digitado) ----------
            Artista? artista = null;

            if (nomeArtista.Length > 0)
            {
                var encontrados = await _context.Artista
                    .Where(a => a.NomeArtistico == nomeArtista)
                    .Take(2)
                    .ToListAsync();

                if (encontrados.Count == 0)
                {
                    ModelState.AddModelError(nameof(model.NomeArtista),
                        "Artista não encontrado. Confira o nome ou cadastre o artista primeiro.");
                }
                else if (encontrados.Count > 1)
                {
                    ModelState.AddModelError(nameof(model.NomeArtista),
                        "Existe mais de um artista com esse nome. Ajuste o cadastro dos artistas.");
                }
                else
                {
                    artista = encontrados[0];

                    if (nomeMusica.Length > 0 &&
                        await _context.Musica.AnyAsync(m => m.Id_Artista == artista.Id_Artista && m.NomeMusica == nomeMusica))
                    {
                        ModelState.AddModelError(nameof(model.NomeMusica), "Este artista já possui uma música com esse nome.");
                    }
                }
            }

            // ---------- Arquivos ----------
            if (model.ArquivoAudio is null || model.ArquivoAudio.Length == 0)
            {
                ModelState.AddModelError(nameof(model.ArquivoAudio), "Envie o arquivo de áudio da música.");
            }
            else
            {
                var erroAudio = ValidarArquivo(model.ArquivoAudio, ExtensoesAudio, TamanhoMaxAudio, "O áudio");
                if (erroAudio != null)
                    ModelState.AddModelError(nameof(model.ArquivoAudio), erroAudio);
            }

            if (model.CapaMusica is { Length: > 0 })
            {
                var erroCapa = ValidarArquivo(model.CapaMusica, ExtensoesCapa, TamanhoMaxCapa, "A capa");
                if (erroCapa != null)
                    ModelState.AddModelError(nameof(model.CapaMusica), erroCapa);
            }

            if (!ModelState.IsValid || artista is null)
            {
                await PreencherListasAsync(model);
                return View(model);
            }

            // ---------- Gravação ----------
            string? caminhoAudio = null;
            string? caminhoCapa = null;

            try
            {
                caminhoAudio = await SalvarArquivoAsync(model.ArquivoAudio!, "audios");

                caminhoCapa = model.CapaMusica is { Length: > 0 }
                    ? await SalvarArquivoAsync(model.CapaMusica, "capas")
                    : CapaPadrao;

                var musica = new Musica
                {
                    NomeMusica = nomeMusica,
                    Id_Artista = artista.Id_Artista,
                    Letra = model.Letra.Trim(),
                    CapaMusica = caminhoCapa,
                    ArquivoAudio = caminhoAudio
                };

                // Album.Id_Musica é obrigatório: ligamos pela navigation property
                // e o EF grava tudo junto, na ordem correta.
                musica.Album.Add(new Album
                {
                    NomeAlbum = nomeAlbum,
                    Id_Artista = musica.Id_Artista,
                    Id_Genero = musica.Id_Genero
                });

                _context.Musica.Add(musica);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao cadastrar a música {NomeMusica}", nomeMusica);

                // Não deixa arquivos órfãos no disco
                RemoverArquivo(caminhoAudio);
                if (caminhoCapa != CapaPadrao)
                    RemoverArquivo(caminhoCapa);

                ModelState.AddModelError(string.Empty, "Não foi possível cadastrar a música. Tente novamente.");
                await PreencherListasAsync(model);
                return View(model);
            }

            TempData["Sucesso"] = $"Música \"{nomeMusica}\" cadastrada com sucesso!";
            return RedirectToAction(nameof(Index));
        }

        // ---------- Auxiliares ----------

        private async Task PreencherListasAsync(CadastrarMusicaViewModel model)
        {
            // Sugestões de artistas para o campo de texto (datalist)
            model.ArtistasSugeridos = await _context.Artista
                .AsNoTracking()
                .Where(a => a.NomeArtistico != null)
                .Select(a => a.NomeArtistico!)
                .Distinct()
                .OrderBy(n => n)
                .ToListAsync();

            // Gêneros disponíveis para marcar
            model.Generos = await _context.Genero
                .AsNoTracking()
                .OrderBy(g => g.Nome_Genero)
                .Select(g => new SelectListItem
                {
                    Value = g.Id_Genero.ToString(),
                    Text = g.Nome_Genero
                })
                .ToListAsync();
        }

        private static string? ValidarArquivo(IFormFile arquivo, string[] extensoesPermitidas, long tamanhoMax, string rotulo)
        {
            var extensao = Path.GetExtension(arquivo.FileName).ToLowerInvariant();

            if (!extensoesPermitidas.Contains(extensao))
                return $"{rotulo} deve ser um dos formatos: {string.Join(", ", extensoesPermitidas)}.";

            if (arquivo.Length > tamanhoMax)
                return $"{rotulo} pode ter no máximo {tamanhoMax / (1024 * 1024)} MB.";

            return null;
        }

        // Salva em wwwroot/uploads/{subpasta} com nome único e devolve o caminho relativo (ex.: /uploads/audios/xxx.mp3)
        private async Task<string> SalvarArquivoAsync(IFormFile arquivo, string subpasta)
        {
            var pasta = Path.Combine(_env.WebRootPath, "uploads", subpasta);
            Directory.CreateDirectory(pasta);

            var extensao = Path.GetExtension(arquivo.FileName).ToLowerInvariant();
            var nomeArquivo = $"{Guid.NewGuid():N}{extensao}";
            var caminhoFisico = Path.Combine(pasta, nomeArquivo);

            await using var stream = new FileStream(caminhoFisico, FileMode.Create);
            await arquivo.CopyToAsync(stream);

            return $"/uploads/{subpasta}/{nomeArquivo}";
        }

        private void RemoverArquivo(string? caminhoRelativo)
        {
            if (string.IsNullOrWhiteSpace(caminhoRelativo))
                return;

            try
            {
                var caminhoFisico = Path.Combine(_env.WebRootPath, caminhoRelativo.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
                if (System.IO.File.Exists(caminhoFisico))
                    System.IO.File.Delete(caminhoFisico);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Não foi possível remover o arquivo {Caminho}", caminhoRelativo);
            }
        }
    }
}
