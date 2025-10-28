using NotificationServices.Interfaces;
using NotificationServices.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NotificationServices.Send
{
    public class MessageSender : INoticeSender
    {
        public void Send(Notification notification)
        {
            Console.WriteLine($"Message to{notification.To} : {notification.Message}");
        }

    }
}
