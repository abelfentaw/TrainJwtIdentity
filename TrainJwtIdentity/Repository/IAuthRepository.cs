using TrainJwtIdentity.DTO;
using TrainJwtIdentity.Model;

namespace TrainJwtIdentity.Repository
{
    public interface IAuthRepository
    {
        Task<TokenResponseDTO> Login(UserDto request);
        Task<string> Registration(UserDto request);
        Task<TokenResponseDTO> RefreshTokenAsync(RefreshTokenResponseDTO request);
    }
}
