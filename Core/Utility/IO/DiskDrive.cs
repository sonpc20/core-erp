using Core.Extensions;
using System.IO;
using System.Text;
using System.Web;
namespace Core.Utility.IO
{
    public class DiskDrive
    {
        public static string LoadFile(string filePath)
        {
            using (var stream = File.Open(filePath, FileMode.Open, FileAccess.Read))
            {
                using (var reader = new StreamReader(stream))
                    return reader.ReadToEnd();
            }
        }

        /// <summary>
        /// Thực hiện đọc file
        /// Bắt đầu từ vị trí nào cho đến hết file
        /// Nhưng chỉ lấy đến đoạn nào có kết thúc là end
        /// </summary>
        /// <param name="filePath"></param>
        /// <param name="position"></param>
        /// <param name="end"></param>
        /// <param name="bufferSize"></param>
        /// <returns></returns>
        public FileIndex ReadBlock(string filePath, int position, string end, int bufferSize = 524288) // 4096000 //0x10000//524288
        {
            byte[] value = new byte[bufferSize];
            int key = 0;

            using (var fsr = new FileStreamReader(filePath))
            {
                fsr.Read(position, bufferSize, ref key, ref value);
            }

            if (key == 0) return null;
            var indexOfEnd = value.LastIndexOf(key, end);
            if (indexOfEnd <= 0) return null;

            return new FileIndex
            {
                Index = position + indexOfEnd,
                Content = Encoding.UTF8.GetString(value, 0, indexOfEnd)
            };
        }

        public FileIndex ReadToEndFrom(string filePath, int position)
        {
            Pair<int, byte[]> data = null;
            using (var fsr = new FileStreamReader(filePath))
            {
                data = fsr.ReadToEndFrom(position);
            }
            if (data == null) return null;
            return new FileIndex
            {
                Index = data.T1,
                Content = Encoding.UTF8.GetString(data.T2)
            };
        }
    }

    public class FileIndex
    {
        public string Content { set; get; }
        public int Index { set; get; }
        public int CompanyId { set; get; }
    }

    public static class StringExtender
    {
        public static string ServerMapPath(this string filePath) => HttpContext.Current.Server.MapPath("~{0}".Frmat(filePath));
        public static string GetFileContent(this string filePath) => DiskDrive.LoadFile(filePath.ServerMapPath());
    }
}
