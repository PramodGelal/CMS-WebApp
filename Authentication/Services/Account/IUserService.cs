using Microsoft.AspNetCore.Mvc;

namespace Authentication.Services.Account
{
    public interface IUserService
    {
        public Task<ServiceResult> CreateUserAsync(string email, string password, string role);

    }
}
