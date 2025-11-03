using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MVVMBasic.Models;

namespace MVVMBasic.Services
{
    class LocalDataService
    {

      #region instance
      private static LocalDataService instance;
        public LocalDataService()
        {
          CreateFakeData();
        }
      public static LocalDataService GetInstance()
        {
            if (instance == null)
            {
              instance = new LocalDataService();
            }
            return instance;
        }
      #endregion
      public List<Message> messages = new List<Message>();
      private void CreateFakeData()
      {
        Message msg1 = new Message()
        {
          Id = "1",
          Sender = "Alice",
          Text = "Hello, how are you?",
          Timestamp = DateTime.Now.AddMinutes(-15),
          UnreadMsg = 2
        };
        Message msg2 = new Message() {
          Id = "2",
          Sender = "Bob",
          Text = "Meeting at 3 PM",
          Timestamp = DateTime.Now.AddHours(-1),
          UnreadMsg = 0
        };
        messages.Add(msg1);
        messages.Add(msg2);
    }

    public List<Message> GetMessages()
    {
      return messages;
    }

  }
}
