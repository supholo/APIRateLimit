using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using RateLimiterApi.API.DTOs;
using RateLimiterApi.core.Abstractions;
using RateLimiterApi.core.Exceptions;

// For more information on enabling MVC for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace RateLimiterApi.API.Controllers
{
    public class RateLimitController : ControllerBase
    {
        private readonly IClientRepository _clientRepository;
        private readonly IRateLimitStratergy _stratergy;

        public RateLimitController(IClientRepository repository, IRateLimitStratergy stratergy)
        {
            _clientRepository = repository;
            _stratergy = stratergy;
        }

        [HttpGet]
        [ProducesResponseType(typeof(AllowResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(AllowResponse), StatusCodes.Status429TooManyRequests)]
        public async Task<IActionResult> CheckAllow(string clientId, CancellationToken ct)
        {
            var client = await _clientRepository.FindAsync(clientId, ct);
            if (client is null)
            {
                throw new ClientNotFoundException(clientId);
            }

            var result = await _stratergy.CheckAndRecordAsync(client.ClientId, client.LimitPerMinute, ct);

            Response.Headers["X-RateLimit-Limit"] = result.Limit.ToString();
            Response.Headers["X-RateLimit-Remaining"] = result.Remaining.ToString();
            Response.Headers["X-RateLimit-Reset"] = result.WindowResetAt.ToUnixTimeSeconds().ToString();

            var body = new AllowResponse
            {
                Allowed = result.Allowed,
                Remaining = result.Remaining,
                Limit = result.Limit,
                WindowResetAt = result.WindowResetAt
            };

            if (!result.Allowed)
            {
                Response.Headers["Retry-After"] = result.RetryAfterSeconds.ToString();
                return StatusCode(StatusCodes.Status429TooManyRequests, body);
            }
            return Ok(body);
        }
    }
}

