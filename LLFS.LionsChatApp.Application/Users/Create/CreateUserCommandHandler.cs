using AutoMapper;
using LLFS.LionsChat.Domain.Contracts;
using LLFS.LionsChat.Domain.Models;
using LLFS.LionsChat.Domain.Security;
using LLFS.LionsChat.Domain.Validation;
using LLFS.LionsChatApp.Application.Response;
using LLFS.LionsChatApp.Application.Users.Create;
using MediatR;

namespace LLFS.LionsChat.Application.Users.Create;

public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, UserForCreationDto>
{
    private readonly IUserRepository _userRepository;
    private readonly IMapper _mapper;

    public CreateUserCommandHandler(IUserRepository userRepository, IMapper mapper)
    {
        _userRepository = userRepository;
        _mapper = mapper;
    }

    public async Task<UserForCreationDto> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {

        //if (string.IsNullOrWhiteSpace(userForCreationDto.UserName) || string.IsNullOrWhiteSpace(userForCreationDto.Password))
        //    return BadRequest(new ApiResponse<UserForCreationDto> { Message = "Username and password are required." });

        //if (!RegistrationValidator.IsValidUserName(userForCreationDto.UserName))
        //    return BadRequest(new ApiResponse<UserForCreationDto> { Message = "Username is required." });

        //if (!RegistrationValidator.IsValidPassword(userForCreationDto.Password))
        //    return BadRequest(new ApiResponse<UserForCreationDto> { Message = "Password must be at least 8 characters long, include 1 number, 1 uppercase letter, and 1 special character." });

        if (await _userRepository.UserExistsAsync(request.UserName))
            throw new InvalidOperationException("User already exists.");

        string hashedPassword = SecurityProvider.HashPassword(request.Password, out string salt);

        var userEntity = new User
        {
            UserName = request.UserName,
            PasswordHash = hashedPassword,
            PasswordSalt = salt,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        await _userRepository.AddUserAsync(userEntity);

        try
        {
            var createdUserDto = _mapper.Map<UserForCreationDto>(userEntity);
            return createdUserDto;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Mapping failed: {ex.Message}\n{ex.StackTrace}");
            throw;
        }
    }
}
