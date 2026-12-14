using AutoMapper;
using MinimalNoteApp.Dtos;
using MinimalNoteApp.Models;

namespace MinimalNoteApp.Mappings
{
    public class UserProfile: Profile
    {
        public UserProfile()
        {
            CreateMap<CreateUserDto, User>().
                ForMember(dest=>dest.PasswordHash,opt=>opt.MapFrom(src=>BCrypt.Net.BCrypt.HashPassword(src.Password)))
                .ForMember
                (dest=>dest.CreatedAt,opt=>opt.MapFrom(src=>DateTime.Now));
            CreateMap<User, ResultNoteDto>();
        }


    }
}
