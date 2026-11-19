namespace NewConsig.ApiAppServidor.Application.DTOs
{
    public class DispositivoPushDto
    {
        /// <summary>Token devolvido por Notifications.getExpoPushTokenAsync() no app (ExponentPushToken[...]).</summary>
        public string Token { get; set; } = string.Empty;
        /// <summary>"ios" ou "android" (Platform.OS).</summary>
        public string? Plataforma { get; set; }
        public string DbName { get; set; } = string.Empty;
    }
}
