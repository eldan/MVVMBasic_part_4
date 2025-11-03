using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MVVMBasic.Models
{
    class Message
    {
      public string Id { get; set; }
      public string? Sender { get; set; }
      public string? Text { get; set; }
      public DateTime Timestamp { get; set; }
      public int UnreadMsg { get; set; }
  }
}
