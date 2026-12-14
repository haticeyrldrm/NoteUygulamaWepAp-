using AutoMapper;
using MinimalNoteApp.Common;
using MinimalNoteApp.Dtos;
using MinimalNoteApp.Models;
using MinimalNoteApp.Repositories.Concretes;
using MinimalNoteApp.Repositories.Interfaces;
using MinimalNoteApp.Services.Repositories;

namespace MinimalNoteApp.Services.Concretes
{
    public class UserService : IUserService
    {

        private readonly IUserRepository _userRepository;
        private readonly IMapper _mapper;

        public UserService(IUserRepository userRepository = null, IMapper mapper = null)
        {
            _userRepository = userRepository;
            _mapper = mapper;
        }


        public async Task<ServiceResult<ResultUserDto>> CreateUserAsync(CreateUserDto dto)
        {
            if (await _userRepository.ExistsByUsernameAsync(dto.Username))
            {
                return ServiceResult<ResultUserDto>.Fail(new List<string> { "Bu kullanıcı adı zaten alınmış" });
            }

            var user = _mapper.Map<User>(dto);
          //  user.CreatedAt = DateTime.Now;

            await _userRepository.AddAsync(user);
            return ServiceResult<ResultUserDto>.Ok(_mapper.Map<ResultUserDto>(user));

        }

        
            


        

        public async Task<ServiceResult<List<ResultUserDto>>> GetAllUsersAsync()
        {
            
            var user= await _userRepository.GetAllUsersAsync();
            return ServiceResult<List<ResultUserDto>>.Ok(_mapper.Map<List<ResultUserDto>>(user));



        }

        public async Task<ServiceResult<ResultUserDto>> GetUserByIdAsync(int id)
        {
           var user = await _userRepository.GetUserByIdAsync(id);
            if(user == null)
            {
                return ServiceResult<ResultUserDto>.Fail(new List<string> { "Kullanıcı bulunamadı" });
            }
            return ServiceResult<ResultUserDto>.Ok(_mapper.Map<ResultUserDto>(user));



        }
    }
}
