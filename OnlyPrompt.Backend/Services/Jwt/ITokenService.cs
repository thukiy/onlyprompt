using OnlyPrompt.Backend.Database.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace OnlyPrompt.Backend.Services.Jwt
{
	public interface ITokenService
	{
		string BuildToken(UserModel user, out DateTime validUntil);
		bool ValidateToken(string token, out ClaimsPrincipal claims);
	}
}
