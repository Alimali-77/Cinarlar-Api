// src\Core\Bilicisoft.Ozerka.OfferApp.Application\Features\IsGrubus\Queries\GetIsGrubuById\GetIsGrubuByIdQueryResponse.cs
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.IsGrublari;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.IsGrublari.Queries.GetIsGrubuById
{
    public class GetIsGrubuByIdQueryResponse
    {
        public IsGrubuListVM IsGrubu { get; set; }
        public bool IsSuccess { get; set; }
    }
}