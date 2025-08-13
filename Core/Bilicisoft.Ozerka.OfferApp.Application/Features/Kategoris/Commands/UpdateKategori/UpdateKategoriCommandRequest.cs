using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Kategoris;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Kategoris.Commands.UpdateKategori;

public class UpdateKategoriCommandRequest : KategoriUpdateModel, IRequest<SingleResponse<UpdateKategoriCommandResponse>>
{

}
