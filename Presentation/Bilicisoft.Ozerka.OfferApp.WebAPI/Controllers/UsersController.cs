using Bilicisoft.Ozerka.OfferApp.Application.Features.UserNots.Commands.CreateUserNot;
using Bilicisoft.Ozerka.OfferApp.Application.Features.UserNots.Queries.GetUserNots;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Users.Commands.CreateUser;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Users.Commands.DeleteUser;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Users.Commands.UpdateUser;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Users.Queries.GetTeknikOfisUsers;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Users.Queries.GetUserById;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Users.Queries.GetUserFilter;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Users.Queries.GetUsers;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bilicisoft.Ozerka.OfferApp.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IMediator _mediator;
        public UsersController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("filter")]
        public async Task<IActionResult> GetPages([FromQuery] GetUserFilterQueryRequest getUserFilterQueryRequest)
        {
            PagedResponse<GetUserFilterQueryResponse> response = await _mediator.Send(getUserFilterQueryRequest);
            return Ok(response);
        }

        [HttpDelete("{Id}")]
        public async Task<IActionResult> Delete([FromRoute] DeleteUserCommandRequest deleteUserCommandRequest)
        {
            SingleResponse<DeleteUserCommandResponse> response = await _mediator.Send(deleteUserCommandRequest);
            return Ok(response);
        }

        [HttpGet("{Id}")]
        public async Task<IActionResult> Gets([FromRoute] GetUserByIdQueryRequest getUserByIdQueryRequest)
        {
            SingleResponse<GetUserByIdQueryResponse> response = await _mediator.Send(getUserByIdQueryRequest);
            return Ok(response);
        }

        [HttpGet]
        public async Task<IActionResult> Gets([FromQuery] GetUsersQueryRequest getUsersQueryRequest)
        {
            ListResponse<GetUsersQueryResponse> response = await _mediator.Send(getUsersQueryRequest);
            return Ok(response);
        }

        /// <summary>
        /// Retrieves all users with TeknikOfisUzmani and TeknikOfisMuduru roles
        /// </summary>
        /// <returns>List of teknik ofis users</returns>
        [HttpGet("teknik-ofis")]
        public async Task<IActionResult> GetTeknikOfisUsers()
        {
            var request = new GetTeknikOfisUsersQueryRequest();
            ListResponse<GetTeknikOfisUsersQueryResponse> response = await _mediator.Send(request);
            return Ok(response);
        }

        /// <summary>
        /// Kullanıcı ve rol bilgilerini ekleme metodudur.
        /// </summary>
        /// <param name="createUserCommandRequest"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateUserCommandRequest createUserCommandRequest)
        {
            SingleResponse<CreateUserCommandResponse> response = await _mediator.Send(createUserCommandRequest);
            return Ok(response);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdateUserCommandRequest updateUserCommandRequest)
        {
            SingleResponse<UpdateUserCommandResponse> response = await _mediator.Send(updateUserCommandRequest);
            return Ok(response);
        }

        [Authorize(AuthenticationSchemes = "User")]
        [HttpGet("user-not")]
        public async Task<IActionResult> GetUserNot([FromQuery] GetUserNotsQueryRequest getUserNotsQueryRequest)
        {
            ListResponse<GetUserNotsQueryResponse> response = await _mediator.Send(getUserNotsQueryRequest);
            return Ok(response);
        }

        [Authorize(AuthenticationSchemes = "User")]
        [HttpPost("user-not")]
        public async Task<IActionResult> CreateUserNot([FromBody] CreateUserNotCommandRequest createUserNotCommandRequest)
        {
            SingleResponse<CreateUserNotCommandResponse> response = await _mediator.Send(createUserNotCommandRequest);
            return Ok(response);
        }
    }
}