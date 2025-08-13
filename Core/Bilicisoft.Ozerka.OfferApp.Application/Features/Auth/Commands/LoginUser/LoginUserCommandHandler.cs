using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services.Authentication;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Auth.Commands
{
    public class LoginUserCommandHandler : IRequestHandler<LoginUserCommandRequest, SingleResponse<LoginUserCommandResponse>>
    {
        private readonly IInternalAuthentication _internalAuthenticationService;
        private readonly IMapper _mapper;

        public LoginUserCommandHandler(IInternalAuthentication internalAuthenticationService, IMapper mapper)
        {
            _mapper = mapper;
            _internalAuthenticationService = internalAuthenticationService;
        }

        public async Task<SingleResponse<LoginUserCommandResponse>> Handle(LoginUserCommandRequest request, CancellationToken cancellationToken)
        {
            Token token = await _internalAuthenticationService.LoginAsync(request.UserNameOrEmail, request.Password, 12000);
            LoginUserCommandResponse response = _mapper.Map<LoginUserCommandResponse>(token);
            return new SingleSuccessResponse<LoginUserCommandResponse>().Success(response);
        }
    }
}