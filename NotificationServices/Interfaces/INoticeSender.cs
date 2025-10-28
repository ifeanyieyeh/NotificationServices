using NotificationServices.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NotificationServices.Interfaces
{
    public interface INoticeSender
    {
        void Send(Notification notification);
    }
   
}
