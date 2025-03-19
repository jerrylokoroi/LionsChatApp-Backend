using AutoMapper;
using FluentValidation;
using LLFS.LionsChat.Domain.Contracts;
using LLFS.LionsChat.Domain.Models;
using LLFS.LionsChat.Domain.Security;
using LLFS.LionsChatApp.Application.Users.Create;
using MediatR;

namespace LLFS.LionsChat.Application.Users.Create;

public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, UserForCreationDto>
{
    private readonly IUserRepository _userRepository;
    private readonly IMapper _mapper;
    private readonly IValidator<CreateUserCommand> _validator;

    public CreateUserCommandHandler(IUserRepository userRepository, IMapper mapper, IValidator<CreateUserCommand> validator)
    {
        _userRepository = userRepository;
        _mapper = mapper;
        _validator = validator;
    }

    public async Task<UserForCreationDto> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        var createUserCommandValidator = await _validator.ValidateAsync(request, cancellationToken);

        if (!createUserCommandValidator.IsValid)
        {
            throw new ValidationException(createUserCommandValidator.Errors);
        }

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
