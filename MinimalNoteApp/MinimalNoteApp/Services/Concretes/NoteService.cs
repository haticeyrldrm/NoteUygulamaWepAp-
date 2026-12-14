using AutoMapper;
using MinimalNoteApp.Common;
using MinimalNoteApp.Dtos;
using MinimalNoteApp.Models;
using MinimalNoteApp.Repositories.Concretes;
using MinimalNoteApp.Services.Repositories;

namespace MinimalNoteApp.Services.Concretes
{
    public class NoteService : INoteService
    {
        private readonly NoteRepository _noteRepository;
        private readonly IMapper _mapper;

        public NoteService(NoteRepository noteRepository, IMapper mapper)
        {
            _noteRepository = noteRepository;
            _mapper = mapper;
        }
        public async Task<ServiceResult<ResultNoteDto>> CreateNoteAsync(CreateNotDto dto)
        {
           var note =_mapper.Map<Note>(dto);
            note.CreatedAt = DateTime.Now;
            await _noteRepository.AddAsync(note);
            var resultDto = _mapper.Map<ResultNoteDto>(note);
            return ServiceResult<ResultNoteDto>.Ok(resultDto);  
        }

        public async Task<ServiceResult<bool>> DeleteNoteAsync(int id)
        {
            var existing =await _noteRepository.GetNoteByIdAsync(id);
            if (existing == null)
            {
                return ServiceResult<bool>.Fail(new List<string> { "Not Bulunamadı" });
            }
            await _noteRepository.DeleteAsync(existing);
            return ServiceResult<bool>.Ok(true);
        }

        public async Task<ServiceResult<List<ResultNoteDto>>> GetAllNoteAsync()
        {
            var notes =await _noteRepository.GetAllNotesAsync();
            var notesDto=_mapper.Map<List<ResultNoteDto>>(notes);
            return ServiceResult<List<ResultNoteDto>>.Ok(notesDto);
                
                
                }

        public async Task<ServiceResult<ResultNoteDto>> GetNoteByIdAsync(int id)
        {
            var note =await _noteRepository.GetNoteByIdAsync(id);
            if (note == null)
            {
                return ServiceResult<ResultNoteDto>.Fail(new List<string> { "Not Bulunamadı" });
            }
            var noteDto =_mapper.Map<ResultNoteDto>(note);
            return ServiceResult<ResultNoteDto>.Ok(noteDto);

        }

        public async Task<ServiceResult<ResultNoteDto>> UpdateNoteAsync(int id, CreateNotDto dto)
        {
            var existingNote= await _noteRepository.GetNoteByIdAsync(id);
            if(existingNote == null)
            {
                return ServiceResult<ResultNoteDto>.Fail(new List<string> { "Not Bulunamadı" });

            }
            existingNote.Title = dto.Title;
            existingNote.Content = dto.Content;
            existingNote.UpdatedAt = DateTime.Now;

            await _noteRepository.UpdateAsync(existingNote);
            var resultDto =_mapper.Map<ResultNoteDto>
                (existingNote);
            return ServiceResult<ResultNoteDto>.Ok (resultDto);

        }
    }
}
