using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Kategoris.Commands.UpdateKategori;

public class UpdateKategoriCommandHandler : IRequestHandler<UpdateKategoriCommandRequest, SingleResponse<UpdateKategoriCommandResponse>>
{
    private readonly IKategoriService _kategoriService;
    private readonly IMapper _mapper;
    public UpdateKategoriCommandHandler(IKategoriService kategoriService, IMapper mapper)
    {
        _mapper = mapper;
        _kategoriService = kategoriService;
    }

    public async Task<SingleResponse<UpdateKategoriCommandResponse>> Handle(UpdateKategoriCommandRequest request, CancellationToken cancellationToken)
    {
        Kategori kategori = _mapper.Map<Kategori>(request);
        bool result = await _kategoriService.UpdateAsync(kategori, cancellationToken);
        return new SingleSuccessResponse<UpdateKategoriCommandResponse>().Success(new() { Result = result });
    }
}
