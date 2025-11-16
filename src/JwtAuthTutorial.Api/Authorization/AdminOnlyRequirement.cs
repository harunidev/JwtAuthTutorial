using Microsoft.AspNetCore.Authorization;

namespace JwtAuthTutorial.Api.Authorization;

public class AdminOnlyRequirement : IAuthorizationRequirement
{
}

