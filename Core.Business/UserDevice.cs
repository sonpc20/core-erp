using Core.Web.WebBase;
using System;

namespace Core.Business
{
    public class UserDevice
    {
        public int UserId { set; get; }
        public Device Device { set; get; }

        public override string ToString() => $"{UserId}-{(byte)Device}";
        public static implicit operator UserDevice(string ud)
        {
            var split = ud.Split('-');
            var result = new UserDevice { };
            result.UserId = Convert.ToInt32(split[0]);
            if (split.Length >= 2) result.Device = (Device)Convert.ToByte(split[1]);
            return result;
        }

        public static UserDevice Empty = new UserDevice { };
    }
}