// src\Core\Bilicisoft.Ozerka.OfferApp.Application\Features\IsGrubus\Commands\BulkCreateTree\BulkCreateTreeCommandRequest.cs
using MediatR;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.IsGrublari;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.IsGrublari.Commands.BulkCreateTree
{
    public class BulkCreateTreeCommandRequest : IRequest<BulkCreateTreeCommandResponse>
    {
        public IsGrubuBulkTreeCreateModel Model { get; set; }
    }
}