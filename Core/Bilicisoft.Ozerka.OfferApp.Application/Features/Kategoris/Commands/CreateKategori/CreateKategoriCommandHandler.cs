using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Kategoris.Queries.GetKategoris;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Kategoris.Commands.CreateKategori;

public class CreateKategoriCommandHandler : IRequestHandler<CreateKategoriCommandRequest, SingleResponse<CreateKategoriCommandResponse>>
{
    private readonly IKategoriService _kategoriService;
    private readonly IMapper _mapper;
    public CreateKategoriCommandHandler(IKategoriService kategoriService, IMapper mapper)
    {
        _kategoriService = kategoriService;
        _mapper = mapper;
    }

    public async Task<SingleResponse<CreateKategoriCommandResponse>> Handle(CreateKategoriCommandRequest request, CancellationToken cancellationToken)
    {
        Kategori kategori = _mapper.Map<Kategori>(request);
        var result = await _kategoriService.CreateAsync(kategori, cancellationToken);
        return new SingleSuccessResponse<CreateKategoriCommandResponse>().Success(new() { Id = result.id, Result = result.result });
    }
}
