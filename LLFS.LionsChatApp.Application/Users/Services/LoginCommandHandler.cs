using AutoMapper;
using LLFS.LionsChat.Domain.Contracts;
using LLFS.LionsChat.Domain.Security;
using LLFS.LionsChatApp.Application.Response;
using LLFS.LionsChatApp.Application.Users.Get;
using MediatR;

namespace LLFS.LionsChat.Application.Users.Services;

public class LoginCommandHandler : IRequestHandler<LoginCommand, LoginResponse>
{
    private readonly IUserRepository _userRepository;
    private readonly ITokenService _tokenService;
    private readonly IMapper _mapper;

    public LoginCommandHandler(IUserRepository userRepository, ITokenService tokenService, IMapper mapper)
    {
        _userRepository = userRepository;
        _tokenService = tokenService;
        _mapper = mapper;
    }

    public async Task<LoginResponse> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var existingUser = await _userRepository.GetUserByUserNameAsync(request.UserName);
        if (existingUser == null) return null;

        if (!SecurityProvider.VerifyPassword(request.Password, existingUser.PasswordHash, existingUser.PasswordSalt))
            return null;

        var token = _tokenService.GenerateToken(existingUser);
        if (string.IsNullOrEmpty(token)) return null;

        var userDto = _mapper.Map<UserDto>(existingUser);

        return new LoginResponse
        {
            Token = token,
            UserDto = userDto,
        };
    }
}
