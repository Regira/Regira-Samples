using EventPlanner.Api.Entities.Users;
using EventPlanner.Api.Infrastructure.Security;
using Microsoft.AspNetCore.Identity;
using Regira.Security.Authentication.Jwt.Abstraction;
using Regira.Security.Authentication.Jwt.Extensions;
using Regira.Security.Authentication.Web.Controllers;

namespace EventPlanner.Api.Controllers;

public class AccountController(ITokenHelper tokenHelper, UserManager<AppUser> userManager,
    IUserClaimsPrincipalFactory<AppUser> claimsFactory, ILogger<AccountController> logger)
    : AccountControllerBase<AppUser>(tokenHelper, userManager, claimsFactory, logger);

public class PasswordController(UserManager<AppUser> userManager)
    : PasswordControllerBase<AppUser>(userManager);

public class UsersController(UserManager<AppUser> userManager)
    : UserControllerBase<AppUser>(userManager)
{
    // creating accounts is an administrator task (the base only requires a signed-in caller)
    protected override Task<bool> CanCreateUser() => Task.FromResult(User.FindRoles().Contains(Roles.Admin));
}
