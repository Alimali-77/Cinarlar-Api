using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services.Authentication;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Auth.Commands.LoginRefreshTokenUser
{
    public class LoginRefreshTokenUserCommandHandler : IRequestHandler<LoginRefreshTokenUserCommandRequest, SingleResponse<LoginRefreshTokenUserCommandResponse>>
    {
        private readonly IInternalAuthentication _internalAuthenticationService;
        private readonly IMapper _mapper;
        public LoginRefreshTokenUserCommandHandler(IInternalAuthentication internalAuthenticationService, IMapper mapper)
        {
            _internalAuthenticationService = internalAuthenticationService;
            _mapper = mapper;
        }

        public async Task<SingleResponse<LoginRefreshTokenUserCommandResponse>> Handle(LoginRefreshTokenUserCommandRequest request, CancellationToken cancellationToken)
        {
            Token? token = await _internalAuthenticationService.RefreshTokenLoginAsync(request.RefreshToken);
            LoginRefreshTokenUserCommandResponse response = _mapper.Map<LoginRefreshTokenUserCommandResponse>(token);
            return new SingleSuccessResponse<LoginRefreshTokenUserCommandResponse>().Success(response);
        }
    }
}
