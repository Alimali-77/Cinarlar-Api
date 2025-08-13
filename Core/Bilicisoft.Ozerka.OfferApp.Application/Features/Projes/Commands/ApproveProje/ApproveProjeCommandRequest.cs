using Bilicisoft.Ozerka.OfferApp.Domain.Enums;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Projes.Commands.ApproveProje
{
    public class ApproveProjeCommandRequest : IRequest<ApproveProjeCommandResponse>
    {
        public long ProjeId { get; set; }
        public long OnaylayanId { get; set; }
        public EnumProjeOnayTuru OnayTuru { get; set; }
        public string Aciklama { get; set; }
        public bool IsApproved { get; set; }
    }
}