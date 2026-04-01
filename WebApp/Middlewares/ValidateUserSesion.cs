using Harmony.Persistence.Entity.Entities;
using Harmony.Persistence.Helpers;

namespace WebApp.Middlewares
{
    public class ValidateUserSesion
    {
        private readonly IHttpContextAccessor _contextAccessor;

        public ValidateUserSesion(IHttpContextAccessor contextAccessor)
        {
            _contextAccessor = contextAccessor;
        }

        public bool HasUserAdmin()
        {
            Users uservm = _contextAccessor.HttpContext.Session.Get<Users>("admin");
            if (uservm == null)
            {
                return false;
            }
            return true;
        }

    }
}
