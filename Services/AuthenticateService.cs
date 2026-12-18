
using Microsoft.AspNetCore.Identity;

namespace apiAluno.Services
{
    public class AuthenticateService : IAuthenticate
    {
        private readonly SignInManager<IdentityUser> signInManager;
        private readonly UserManager<IdentityUser> userManager;

        public AuthenticateService(
            SignInManager<IdentityUser> signInManager,
            UserManager<IdentityUser> userManager)
        {
            this.signInManager = signInManager;
            this.userManager = userManager;
        }

        public async Task<bool> Authenticate(string email, string password)
        {
            var result = await signInManager.PasswordSignInAsync(
                email,
                password,
                false,
                lockoutOnFailure: false
            );

            return result.Succeeded;
        }

        public Task Logout()
        {
            return signInManager.SignOutAsync();
        }

        public async Task<bool> RegisterUser(string email, string password)
        {
            var appUser = new IdentityUser
            {
                UserName = email,
                Email = email
            };

            var result = await userManager.CreateAsync(appUser, password);

            if (result.Succeeded)
            {
                await signInManager.SignInAsync(appUser, isPersistent: false);
            }

            return result.Succeeded;
        }
    }
}
