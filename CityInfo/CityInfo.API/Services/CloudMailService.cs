namespace CityInfo.API.Services
{
    public class CloudMailService: IMailService
    {
        private string _mailto = "admin@gmail.com";
        private string _mailfrom = "noreply@gmail.com";
        public void Send(string subject, string message)
        {
            Console.WriteLine($"Mail from {_mailfrom} to {_mailto}, with {nameof(CloudMailService)}");
            Console.WriteLine($"Subject: {subject}");
            Console.WriteLine($"Message: {message}");
        }
    }
}
