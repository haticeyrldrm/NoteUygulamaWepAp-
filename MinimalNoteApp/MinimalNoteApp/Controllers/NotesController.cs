using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MinimalNoteApp.Datas;
using MinimalNoteApp.Dtos;
using MinimalNoteApp.Models;
using MinimalNoteApp.Repositories.Interfaces;
using MinimalNoteApp.Services.Repositories;

namespace MinimalNoteApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotesController : ControllerBase
    {
       private readonly INoteService _noteRepository;
        public NotesController(INoteService noteRepository)
        {
            _noteRepository = noteRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetNotes()
        {
           var result =await _noteRepository.GetAllNoteAsync();
            return Ok(result);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<ResultNoteDto>> GetNote(int id)
        {
            var result = await _noteRepository.GetNoteByIdAsync(id);
            if(!result.Success)
            {
              return BadRequest(result.Errors);
            }

            return Ok(result.Data);
        }

        [HttpPost]
        public async Task<ActionResult> CreateNote(CreateNotDto creatNoteDto)
        {
           
            var result = await _noteRepository.CreateNoteAsync(creatNoteDto);
            if(!result.Success)
            {
                return BadRequest(result.Errors);
            }
            return CreatedAtAction(nameof(GetNote), new { id = result.Data.Id }, result.Data);

        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateNote(int id, CreateNotDto updateNoteDto)
        {
           var result = await _noteRepository.UpdateNoteAsync(id, updateNoteDto);
            if(!result.Success)
            {
                return BadRequest(result.Errors);
            }
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteNote(int id)
        {
           var result = await _noteRepository.DeleteNoteAsync(id);
            if(!result.Success)
            {
                return BadRequest(result.Errors);
            }
            return NoContent();
        }












    }
}
