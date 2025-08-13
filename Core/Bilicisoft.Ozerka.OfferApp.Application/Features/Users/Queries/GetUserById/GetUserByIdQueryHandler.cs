using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Users;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Users.Queries.GetUserById
{
    public class GetUserByIdQueryHandler : IRequestHandler<GetUserByIdQueryRequest, SingleResponse<GetUserByIdQueryResponse>>
    {
        private readonly IUserService _userService;
        private readonly IMapper _mapper;
        public GetUserByIdQueryHandler(
            IUserService userService,
            IMapper mapper)
        {
            _mapper = mapper;
            _userService = userService;
        }

        public async Task<SingleResponse<GetUserByIdQueryResponse>> Handle(GetUserByIdQueryRequest request, CancellationToken cancellationToken)
        {
            UserTalepSingleVM data = await _userService.GetByIdAsync(request.Id, cancellationToken);
            var mapData = _mapper.Map<GetUserByIdQueryResponse>(data);
            return new SingleSuccessResponse<GetUserByIdQueryResponse>().Success(mapData);
        }
    }
}
