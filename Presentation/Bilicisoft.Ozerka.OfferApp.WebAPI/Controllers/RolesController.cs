using Bilicisoft.Ozerka.OfferApp.Application.Features.Roles.Commands.CreateRole;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Roles.Commands.UpdateRole;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Roles.Queries.GetRoleById;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Roles.Queries.GetRoles;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Bilicisoft.Ozerka.OfferApp.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RolesController : ControllerBase
    {
        private readonly IMediator _mediator;
        public RolesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Rol listeleme metodudur.
        /// </summary>
        /// <param name="getRolesQueryRequest"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetFilter([FromQuery] GetRolesQueryRequest getRolesQueryRequest)
        {
            PagedResponse<GetRolesQueryResponse> response = await _mediator.Send(getRolesQueryRequest);
            return Ok(response);
        }

        /// <summary>
        /// Rol detay metodudur.
        /// </summary>
        /// <param name="getRoleByIdQueryRequest"></param>
        /// <returns></returns>
        [HttpGet("{Id}")]
        public async Task<IActionResult> GetById([FromRoute] GetRoleByIdQueryRequest getRoleByIdQueryRequest)
        {
            SingleResponse<GetRoleByIdQueryResponse> response = await _mediator.Send(getRoleByIdQueryRequest);
            return Ok(response);
        }

        /// <summary>
        /// Rol ekleme metodudur.
        /// </summary>
        /// <param name="createRoleCommandRequest"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateRoleCommandRequest createRoleCommandRequest)
        {
            SingleResponse<CreateRoleCommandResponse> response = await _mediator.Send(createRoleCommandRequest);
            return Ok(response);
        }

        /// <summary>
        /// Rol güncelleme metodudur.
        /// </summary>
        /// <param name="updateRoleCommandRequest"></param>
        /// <returns></returns>
        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdateRoleCommandRequest updateRoleCommandRequest)
        {
            SingleResponse<UpdateRoleCommandResponse> response = await _mediator.Send(updateRoleCommandRequest);
            return Ok(response);
        }
    }
}
