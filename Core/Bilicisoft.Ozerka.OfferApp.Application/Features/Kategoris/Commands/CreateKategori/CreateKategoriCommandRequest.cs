using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Kategoris;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Kategoris.Commands.CreateKategori;

public class CreateKategoriCommandRequest : KategoriCreateModel, IRequest<SingleResponse<CreateKategoriCommandResponse>>
{

}
