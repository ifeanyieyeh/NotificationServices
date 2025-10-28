using NotificationServices.Models;
using NotificationServices.Send;
using NotificationServices.Services;

namespace NotificationServices
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Notification Services \n");

            var notification = new Notification("Ifeanyichukwu Eyeh", "Hello from here");

            var emailSender = new EmailSend();
            var messageSender = new MessageSender();

            var notifyService = new NotifyServices();

            notifyService.RegisterSender(emailSender);
            notifyService.RegisterSender(emailSender);

            Console.WriteLine("Sending an Email");
            notifyService.SendToEveryone(notification);

            Console.WriteLine("\n All Notification sent");

            Console.WriteLine("\n Press any key to leave");


        }
    }
}

