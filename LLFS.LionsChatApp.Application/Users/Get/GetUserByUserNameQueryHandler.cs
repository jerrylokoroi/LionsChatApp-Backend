using AutoMapper;
using LLFS.LionsChat.Domain.Contracts;
using LLFS.LionsChatApp.Application.Users.Get;
using MediatR;

namespace LLFS.LionsChat.Application.Users.Get;

public class GetUserByUserNameQueryHandler : IRequestHandler<GetUserByUserNameQuery, UserDto>
{
    private readonly IUserRepository _userRepository;
    private readonly IMapper _mapper;

    public GetUserByUserNameQueryHandler(IUserRepository userRepository, IMapper mapper)
    {
        _userRepository = userRepository;
        _mapper = mapper;
    }

    public async Task<UserDto> Handle(GetUserByUserNameQuery request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetUserByUserNameAsync(request.UserName);
        return user == null ? null : _mapper.Map<UserDto>(user);
    }
}
