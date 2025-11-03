using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MVVMBasic.Models;
using MVVMBasic.Services;

namespace MVVMBasic.ViewModels
{
    class WhatsappViewModel : ViewModelBase
    {
      private List<Message> messages;

      public List<Message> Messages
      {
        get { return messages; }
        set {
          messages = value;
          OnPropertyChanged();
        }
      }

    public WhatsappViewModel()
      {
        //messages = new List<Message>
        //{
        //  new Message { Id = "1", Sender = "Alice", Text = "Hello!", Timestamp = DateTime.Now.AddMinutes(-15), UnreadMsg = 2 },
        //  new Message { Id = "2", Sender = "Bob", Text = "How are you?", Timestamp = DateTime.Now.AddMinutes(-10), UnreadMsg = 0 },
        //  new Message { Id = "3", Sender = "Charlie", Text = "Let's meet up.", Timestamp = DateTime.Now.AddMinutes(-5), UnreadMsg = 1 }
        //};
        Messages = LocalDataService.GetInstance().GetMessages();
    }

  }
}
