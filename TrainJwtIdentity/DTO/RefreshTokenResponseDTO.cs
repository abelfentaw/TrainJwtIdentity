namespace TrainJwtIdentity.DTO
{
    public class RefreshTokenResponseDTO
    {
        public int id { get; set; }
        public required string RefreshToken { get; set; }
    }
}
