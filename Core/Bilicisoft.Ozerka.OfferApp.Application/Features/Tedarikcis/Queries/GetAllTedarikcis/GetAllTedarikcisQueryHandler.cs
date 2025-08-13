//using System.Collections.Generic;
//using System.Linq;
//using System.Threading;
//using System.Threading.Tasks;
//using AutoMapper;
//using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
//using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
//using MediatR;

//namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Tedarikcis.Queries.GetAllTedarikcis
//{
//    public class GetAllTedarikcisQueryHandler : IRequestHandler<GetAllTedarikcisQueryRequest, ListResponse<GetAllTedarikcisQueryResponse>>
//    {
//        private readonly ITedarikciService _tedarikciService;
//        private readonly IMapper _mapper;

//        public GetAllTedarikcisQueryHandler(ITedarikciService tedarikciService, IMapper mapper)
//        {
//            _tedarikciService = tedarikciService;
//            _mapper = mapper;
//        }

//        public async Task<ListResponse<GetAllTedarikcisQueryResponse>> Handle(
//            GetAllTedarikcisQueryRequest request,
//            CancellationToken cancellationToken)
//        {
//            // The service method we'll create soon: GetAllAsync()
//            var allData = await _tedarikciService.GetAllAsync(cancellationToken);

//            var mappedData = _mapper.Map<List<GetAllTedarikcisQueryResponse>>(allData);
//            return new ListSuccessResponse<GetAllTedarikcisQueryResponse>().Success(mappedData);
//        }
//    }
//}
