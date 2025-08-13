using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Users;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Users.Commands.CreateUser
{
    public class CreateUserCommandHandler : IRequestHandler<CreateUserCommandRequest, SingleResponse<CreateUserCommandResponse>>
    {
        private readonly IUserService _userService;
        private readonly IMapper _mapper;
        public CreateUserCommandHandler(
            IUserService userService,
            IMapper mapper
            )
        {
            _userService = userService;
            _mapper = mapper;
        }
        public async Task<SingleResponse<CreateUserCommandResponse>> Handle(CreateUserCommandRequest request, CancellationToken cancellationToken)
        {
            UserCreateModel model = _mapper.Map<UserCreateModel>(request);
            (bool result, long id) result = await _userService.CreateAsync(model);
            return new SingleSuccessResponse<CreateUserCommandResponse>().Success(new() { Id = result.id, Result = result.result });
        }
    }
}
