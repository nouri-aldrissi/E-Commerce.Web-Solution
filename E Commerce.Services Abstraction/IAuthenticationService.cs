using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using E_Commerce.Shared.CommenResult;
using E_Commerce.Shared.DTOs.IdentityDTOs;

namespace E_Commerce.Services_Abstraction
{
    public interface IAuthenticationService
    {
        Task<Result<UserDTO>> LoginAsync(LoginDTO loginDTO);

        Task<Result<UserDTO>> RegisterAsync(RegisterDTO  registerDTO);

       
    }
}
