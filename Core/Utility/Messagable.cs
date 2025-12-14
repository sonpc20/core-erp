using System;

namespace Core.Utility
{
    public abstract class Messagable
    {
        public event Action<string> Message;
        public virtual void ShowMessage(string msg) => Message?.Invoke(msg);
    }
}