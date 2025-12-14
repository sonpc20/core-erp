using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Core.Extensions;

namespace Core.Utility.Sockets
{
    /// <summary>
    /// Cache các Msg theo từng luồng
    /// Việc cache sẽ lưu lại ví dụ như: 
    /// MsgInfo từ đấu đó thì gồm những Msg nào    
    /// Khi khởi tạo Connection, thì tùy theo connection này nhận nhiệm vụ xử lý MsgInfo từ khối nào gửi đến
    /// thì sẽ tạo tập các Msg để đón nhận các MsgInfo và xử lý tương ứng
    /// </summary>
    public class MsgFromCache : DictionaryCacheBase<Assembly, Dictionary<MsgFrom, List<Type>>, MsgFromCache>
    {
        protected override Dictionary<MsgFrom, List<Type>> GetValueForDic(Assembly key)
        {
            return key.GetTypes() // Tìm tất cả các type Assembly Staxi.Servers
                   .Where(t => !t.IsAbstract)               // Loại trừ các type là abstract ra. Vì abstract thì không khởi tạo constructor được
                   .Where(t => t.CompareType(typeof(Msg)))  // Chỉ lấy các class là Msg được đánh dấu MsgAttribute thôi. Các class không phải là Msg thì loại
                   .Select(t => new Result { Type = t, MsgAttribute = t.GetAttribute<MsgAttribute>() }) // Select để lấy được cặp type Msg và MsgAttribute
                   .Where(t => t.MsgAttribute != null)      // Loại từ các Msg không được đánh dấu MsgAttribute
                   .GroupBy(t => t.MsgAttribute.MsgFrom)
                   .ToDictionary(g => g.Key, g=> g.Select(gi => gi.Type).ToList());

                    //.FirstOrDefault(g => g.Key == key);      // Phân nhóm từng luồng (từng MsgFrom) thì có tập lệnh gì và từ đó với MsgFrom key đầu vào thì suy ra tập lệnh cần trả ra
            //return group == null ? new List<Type> { } : group.Select(gi => gi.Type).ToList();
        }

        public class Result
        {
            public Type Type { set; get; }
            public MsgAttribute MsgAttribute { set; get; }
        }
    }

    public static class MsgFromExtension
    {
        /// <summary>
        /// Phương thức hỗ trợ từ luồng hệ thống suy ra tập lệnh
        /// Các tập lệnh được lấy ra từ MsgFromCache
        /// </summary>
        /// <param name="msgFrom"></param>
        /// <returns></returns>
        public static List<Type> GetMsgs(this MsgFrom msgFrom, Type type)
        {
            MsgFromCache.Inst[type.Assembly].TryGetValue(msgFrom, out List<Type> types);
            return types ?? new List<Type>();
        }
    }
}