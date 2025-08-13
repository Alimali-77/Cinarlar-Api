// src\Core\Bilicisoft.Ozerka.OfferApp.Application\Features\IsGrubus\Commands\CloneTree\CloneTreeCommandRequest.cs
using MediatR;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.IsGrublari;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.IsGrublari.Commands.CloneTree
{
    public class CloneTreeCommandRequest : IRequest<CloneTreeCommandResponse>
    {
        public IsGrubuTreeCloneModel Model { get; set; }
    }
}