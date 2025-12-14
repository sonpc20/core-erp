using System;

namespace Core.Sites.Libraries
{
    [AttributeUsage(AttributeTargets.All)]
    public class NotDoneAttribute : Attribute
    {
        public string Author { set; get; }
    }

    [AttributeUsage(AttributeTargets.All)]
    public class DoneAttribute : Attribute 
    {
        public string Author { set; get; }
    }
}