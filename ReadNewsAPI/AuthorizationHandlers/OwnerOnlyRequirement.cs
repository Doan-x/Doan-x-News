using Microsoft.AspNetCore.Authorization;

namespace ReadNewsAPI.AuthorizationHandlers
{
    public class OwnerOnlyRequirement: IAuthorizationRequirement
    {
    }
}
