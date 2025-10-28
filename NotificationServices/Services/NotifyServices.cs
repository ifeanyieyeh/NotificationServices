using NotificationServices.Interfaces;
using NotificationServices.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NotificationServices.Services
{
    public class NotifyServices
    {
        private readonly List<INoticeSender> _senders = new();

        public void RegisterSender(INoticeSender sender)
        {
            _senders.Add(sender);
        }

        public void SendToEveryone(Notification notification)
        {
            foreach (var sender in _senders)
            {
                sender.Send(notification);
            }
        }
    }
}
