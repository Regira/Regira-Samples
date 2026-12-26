using AssetHub.Api.Data;
using AssetHub.Api.Infrastructure.Security;
using Microsoft.AspNetCore.Identity;
using Regira.Security.Authentication.Jwt.Abstraction;
using Regira.Security.Authentication.Jwt.Extensions;
using Regira.Security.Authentication.Web.Controllers;

namespace AssetHub.Api.Controllers;

// Route templates + [ApiController] are inherited from the bases (auth, auth/password, users)
public class AccountController(ITokenHelper tokenHelper, UserManager<AppUser> userManager,
    IUserClaimsPrincipalFactory<AppUser> claimsFactory, ILogger<AccountController> logger)
    : AccountControllerBase<AppUser>(tokenHelper, userManager, claimsFactory, logger);

public class PasswordController(UserManager<AppUser> userManager)
    : PasswordControllerBase<AppUser>(userManager);

public class UsersController(UserManager<AppUser> userManager)
    : UserControllerBase<AppUser>(userManager)
{
    // POST users carries no role check of its own: only administrators may create accounts
    protected override Task<bool> CanCreateUser() => Task.FromResult(User.FindRoles().Contains(Roles.Admin));
}
