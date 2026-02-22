using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using RateLimiterApi.API.DTOs;
using RateLimiterApi.core.Abstractions;
using RateLimiterApi.core.Domain;
using RateLimiterApi.core.Exceptions;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace RateLimiterApi.API.Controllers
{
    [ApiController]
    [Route("clients")]
    [Produces("application/json")]
    public class ClientController : ControllerBase
    {

        private readonly IClientRepository _clientRepository;
        private readonly IValidator<RegisterClientRequest> _validator;

        public ClientController(IClientRepository repository, IValidator<RegisterClientRequest> validator)
        {
            _clientRepository = repository;
            _validator = validator;
        }
        // GET: /<controller>/
        [HttpPost]
        [ProducesResponseType(typeof(RegisterClientResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> RegisterClient(RegisterClientRequest request, CancellationToken ct)
        {
            var validation = await _validator.ValidateAsync(request, ct);
            if (!validation.IsValid)
            {
                return BadRequest(new ErrorResponse
                {
                    Type = "https",
                    Title = "Validation Failed",
                    Status = 400,
                    Errors = validation.ToDictionary()
                });

            }

            var client = new Client(request.ClinetId, request.LimitPerMinute);
            var saved = await _clientRepository.UpsertAsync(client, ct);

            var response = new RegisterClientResponse
            {
                ClinetId = saved.ClientId,
                LimitPerMinute = saved.LimitPerMinute,
                RegisteredAt = saved.RegisteredAt,
                Message = $"Client '{saved.ClientId}' registered with  {saved.LimitPerMinute} request/minute"
            };

            return CreatedAtAction(nameof(GetClient), new { clientId = saved.ClientId }, response);
        }

        [HttpGet]
        [ProducesResponseType(typeof(RegisterClientResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetClient(string clientId, CancellationToken ct)
        {
            var client = await _clientRepository.FindAsync(clientId, ct);
            if (client is null)
            {
                throw new ClientNotFoundException(clientId);
            }

            return Ok(new RegisterClientResponse
            {
                ClinetId = client.ClientId,
                LimitPerMinute = client.LimitPerMinute,
                RegisteredAt = client.RegisteredAt,
                Message = String.Empty
            });
        }
    }
}

