using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using UserManagement.Core.DTOs.Request;
using UserManagement.Core.DTOs.Response;
using UserManagement.Core.Interfaces;

namespace UserManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategorieController : ControllerBase
    {
        private readonly ICategorieService _categorieService;

        public CategorieController(ICategorieService categorieService)
        {
            _categorieService = categorieService;
        }

        // GET: api/categorie
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CategorieDto>>> GetAll()
        {
            var categories = await _categorieService.GetAllAsync();
            return Ok(categories);
        }

        // GET: api/categorie/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<CategorieDto>> GetById(int id)
        {
            var categorie = await _categorieService.GetByIdAsync(id);
            if (categorie == null)
                return NotFound($"Catégorie avec ID {id} introuvable.");

            return Ok(categorie);
        }

        // POST: api/categorie
        [HttpPost]
        public async Task<ActionResult<CategorieDto>> Create([FromBody] CreateCategorieDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var createdCategorie = await _categorieService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = createdCategorie.Id }, createdCategorie);
        }

        // PUT: api/categorie/{id}
        [HttpPut("{id}")]
        public async Task<ActionResult<CategorieDto>> Update(int id, [FromBody] UpdateCategorieDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var updatedCategorie = await _categorieService.UpdateAsync(id, dto);
            if (updatedCategorie == null)
                return NotFound($"Catégorie avec ID {id} introuvable.");

            return Ok(updatedCategorie);
        }

        // DELETE: api/categorie/{id}
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var deleted = await _categorieService.DeleteAsync(id);
            if (!deleted)
                return NotFound($"Catégorie avec ID {id} introuvable.");

            return NoContent();
        }
    }
}
