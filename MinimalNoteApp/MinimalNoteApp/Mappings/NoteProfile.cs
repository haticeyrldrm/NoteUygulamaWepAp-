using AutoMapper;
using MinimalNoteApp.Dtos;
using MinimalNoteApp.Models;

namespace MinimalNoteApp.Mappings
{
    public class NoteProfile : Profile
    {
        public NoteProfile()
        {
            CreateMap<Note, ResultNoteDto>();
            CreateMap<CreateNotDto, Note>();
        }
    }
}
