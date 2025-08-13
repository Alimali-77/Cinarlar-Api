using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.UnitOfWork;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.UserNots.Commands.CreateUserNot
{
    public class CreateUserNotCommandHandler : IRequestHandler<CreateUserNotCommandRequest, SingleResponse<CreateUserNotCommandResponse>>
    {
        private readonly IUserNotService _userNotService;
        private readonly IMapper _mapper;
        public CreateUserNotCommandHandler(IUserNotService userNotService, IMapper mapper)
        {
            _mapper = mapper;
            _userNotService = userNotService;
        }

        public async Task<SingleResponse<CreateUserNotCommandResponse>> Handle(CreateUserNotCommandRequest request, CancellationToken cancellationToken)
        {
            var mapModel = _mapper.Map<UserNot>(request);
            (bool result, long id) result = new();
            if (request.Id == 0)
                result = await _userNotService.CreateAsync(mapModel, cancellationToken);
            else
                result = await _userNotService.UpdateAsync(mapModel, cancellationToken);
            return new SingleSuccessResponse<CreateUserNotCommandResponse>().Success(new() { Id = result.id, Result = result.result });
        }
    }
}
