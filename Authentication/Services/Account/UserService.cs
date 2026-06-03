using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ActionConstraints;

namespace Authentication.Services.Account
{
    public class UserService : IUserService
    {

        private readonly IEmailSender _emailSender;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;

        public UserService(
            IEmailSender emailSender,
            UserManager<IdentityUser> userManager,
            SignInManager<IdentityUser> signInManager)
        {
            _emailSender = emailSender;
            _userManager = userManager;
            _signInManager = signInManager;
        }
        public async Task<ServiceResult> CreateUserAsync(string email, string password, string role)
        {
            var existingUser = await _userManager.FindByEmailAsync(email);
            if (existingUser != null)
            {
                return new ServiceResult { Success = false, Message = "User already exists." };
            }
            var user = new IdentityUser { UserName = email, Email = email };
            var result = await _userManager.CreateAsync(user, password );

            if (result.Succeeded)
            {
                // ROLE ASSIGNMENT
                await _userManager.AddToRoleAsync(user, role);

                return new ServiceResult { Success = true, Message = "User created successfully." };
            }
            return new ServiceResult { Success = false, Message = "Failed to create user." };


        }
    }
}
