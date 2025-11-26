using DSW1_T1_BARRANTES_CARLOS.Data;
using DSW1_T1_BARRANTES_CARLOS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DSW1_T1_BARRANTES_CARLOS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CursosController : ControllerBase
    {
        private readonly BibliotecaContext _context;

        public CursosController(BibliotecaContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Curso>>> GetCursos()
        {
            return await _context.Cursos
                .Include(c => c.NivelAcademico)
                .ToListAsync();
        }

        [HttpGet("PorNivel/{nivelAcademicoId}")]
        public async Task<ActionResult<IEnumerable<Curso>>> ListarCursosPorNivel(int nivelAcademicoId)
        {
            var cursos = await _context.Cursos
                .Include(c => c.NivelAcademico)
                .Where(c => c.NivelAcademicoId == nivelAcademicoId)
                .ToListAsync();

            if (!cursos.Any())
            {
                return NotFound($"No se encontraron cursos para el nivel académico ID {nivelAcademicoId}");
            }

            return cursos;
        }

        [HttpPost]
        public async Task<ActionResult<Curso>> PostCurso(Curso curso)
        {
            var nivelAcademico = await _context.NivelesAcademicos
                .FindAsync(curso.NivelAcademicoId);

            if (nivelAcademico == null)
            {
                return BadRequest($"No existe el nivel académico con ID {curso.NivelAcademicoId}");
            }

            var cursoExistente = await _context.Cursos
                .FirstOrDefaultAsync(c => c.CodigoCurso == curso.CodigoCurso);

            if (cursoExistente != null)
            {
                return BadRequest($"Ya existe un curso con el código {curso.CodigoCurso}");
            }

            _context.Cursos.Add(curso);
            await _context.SaveChangesAsync();

            await _context.Entry(curso)
                .Reference(c => c.NivelAcademico)
                .LoadAsync();

            return CreatedAtAction(nameof(GetCursos), new { id = curso.CursoId }, curso);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutCurso(int id, Curso curso)
        {
            if (id != curso.CursoId)
            {
                return BadRequest("El ID del curso no coincide con el ID de la URL");
            }

            var cursoExistente = await _context.Cursos.FindAsync(id);
            if (cursoExistente == null)
            {
                return NotFound($"No se encontró el curso con ID {id}");
            }

            var nivelAcademico = await _context.NivelesAcademicos
                .FindAsync(curso.NivelAcademicoId);

            if (nivelAcademico == null)
            {
                return BadRequest($"No existe el nivel académico con ID {curso.NivelAcademicoId}");
            }

            var cursoConMismoCodigo = await _context.Cursos
                .FirstOrDefaultAsync(c => c.CodigoCurso == curso.CodigoCurso && c.CursoId != id);

            if (cursoConMismoCodigo != null)
            {
                return BadRequest($"Ya existe otro curso con el código {curso.CodigoCurso}");
            }

            cursoExistente.CodigoCurso = curso.CodigoCurso;
            cursoExistente.NombreCurso = curso.NombreCurso;
            cursoExistente.Creditos = curso.Creditos;
            cursoExistente.HorasSemanales = curso.HorasSemanales;
            cursoExistente.NivelAcademicoId = curso.NivelAcademicoId;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CursoExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        private bool CursoExists(int id)
        {
            return _context.Cursos.Any(e => e.CursoId == id);
        }
    }
}
