using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Users;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Users.Commands.UpdateUser
{
    public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommandRequest, SingleResponse<UpdateUserCommandResponse>>
    {
        private readonly IUserService _userService;
        private readonly IMapper _mapper;
        public UpdateUserCommandHandler(IUserService userService, IMapper mapper)
        {
            _userService = userService;
            _mapper = mapper;
        }
        public async Task<SingleResponse<UpdateUserCommandResponse>> Handle(UpdateUserCommandRequest request, CancellationToken cancellationToken)
        {
            UserUpdateModel model = _mapper.Map<UserUpdateModel>(request);
            bool result = await _userService.UpdateAsync(model);
            return new SingleSuccessResponse<UpdateUserCommandResponse>().Success(new() { Result = result });
        }
    }
}
