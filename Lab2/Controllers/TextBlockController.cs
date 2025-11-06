using Lab2.DTOs;
using Lab2.Models;
using Lab2.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Lab2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TextBlockController : Controller
    {
        private readonly ITextBlockRepository _repository;

        public TextBlockController(ITextBlockRepository repository)
        {
            _repository = repository;
        }

        // Повертає всі текстові блоки
        [HttpGet]
        public async Task<ActionResult<List<TextBlockOutputDto>>> GetAll()
        {
            var textBlocks = await _repository.GetAllAsync();
            return Ok(textBlocks.Select(a => new TextBlockOutputDto
            {
                Id = a.Id,
                Text = a.Text,
                XCoordinate = a.XCoordinate,
                YCoordinate = a.YCoordinate,
                FontSize = a.FontSize,
                Style = a.Style
            }));
        }

        // Повертає текстовий блок з конкретним ID
        [HttpGet("{id}")]
        public async Task<ActionResult<TextBlockOutputDto>> GetById(int id)
        {
            var textBlock = await _repository.GetByIdAsync(id);
            if (textBlock == null)
            {
                return NotFound();
            }
            return Ok(textBlock);
        }

        // Додає новий текстовий блок
        [HttpPost]
        public async Task<ActionResult<TextBlockOutputDto>> Add(TextBlockCreateDto dto)
        {
            var textBlock = new TextBlock
            {
                Text = dto.Text,
                XCoordinate = dto.XCoordinate,
                YCoordinate = dto.YCoordinate,
                FontSize = dto.FontSize,
                Style = dto.Style
            };
            await _repository.AddAsync(textBlock);
            return Ok(new TextBlockOutputDto
            {
                Id = textBlock.Id,
                Text = dto.Text,
                XCoordinate = dto.XCoordinate,
                YCoordinate = dto.YCoordinate,
                FontSize = dto.FontSize,
                Style = dto.Style
            });
        }

        // Оновлює текстовий блок з конкретним ID
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, TextBlockCreateDto dto)
        {
            var textBlock = await _repository.GetByIdAsync(id);
            if (textBlock == null)
            {
                return NotFound();
            }

            textBlock.Text = dto.Text;
            textBlock.XCoordinate = dto.XCoordinate;
            textBlock.YCoordinate = dto.YCoordinate;
            textBlock.FontSize = dto.FontSize;
            textBlock.Style = dto.Style;
            await _repository.UpdateAsync(textBlock);
            return NoContent();
        }

        // Видаляє текстовий блок з конкретним ID
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var textBlock = await _repository.GetByIdAsync(id);
            if (textBlock == null)
            {
                return NotFound();
            }
            await _repository.DeleteAsync(textBlock);
            return NoContent();
        }

        // Видаляє всі текстові блоки
        [HttpDelete]
        public async Task<IActionResult> DeleteAll()
        {
            await _repository.DeleteAllAsync();
            return NoContent();
        }
    }
}
