using System;
using FluentValidation;

namespace RateLimiterApi.API.DTOs
{
	public class RegisterClientRequestValidator : AbstractValidator<RegisterClientRequest>
	{

		private const int MaxClientIdLength = 100;
		private const int MaxLimitPerMinute = 100_000;

		public RegisterClientRequestValidator()
		{
			RuleFor(x => x.ClinetId)
				.NotEmpty().WithMessage("Client ID is required")
				.MaximumLength(MaxClientIdLength).WithMessage($"clientId must not exceed {MaxClientIdLength} character")
				.Matches(@"^[a-zA-Z0-9_\-\.]+$").WithMessage("Clientid may only contain letters");

			RuleFor(x => x.LimitPerMinute)
				.GreaterThan(0).WithMessage("LimitPerMinute must be Greater then 0")
				.LessThanOrEqualTo(MaxLimitPerMinute).WithMessage($"limitPerMinute must not exceed {MaxLimitPerMinute}");
		}
	}
}

