using Core.Web.WebBase;
using System;
using System.Collections.Generic;
using System.Linq;
namespace Core.Business
{
    public partial class Const
    {
        public const string Admin = "admin";
        public const string SuperAdmin = "superadmin";
    
        public const string BLACK = "#000000";

        public const string GreaterOrEqual = "≥";
        public const string LesserOrEqual = "≤";

        [Label("Mã tài khoản kế toán. Định nghĩa theo chuẩn bộ tài chính.")] public const string ACC_01 = "ACC_01";
        [Label("Mã gợi ý để dễ nhớ hơn")] public const string ACC_02 = "ACC_02";
        [Label("Tài khoản kế toán cha")] public const string ACC_03 = "ACC_03";
        [Label("Giá trị được nghịch đảo dấu khi hiển thị ở báo cáo")] public const string ACC_04 = "ACC_04";

        [Label("Vui lòng chọn {0} cấp thấp nhất")] public const string ACC_M1 = "ACC_M1_{0}";
        [Label("Không thể sửa vì dữ liệu đã được sử dụng")] public const string ACC_M4 = "ACC_M4";
        [Label("Không thể chọn tài khoản cha {0} vì đã được sử dụng ở cấu hình")] public const string ACC_M5 = "ACC_M5_{0}";

        #region Core
        [Label("Không tìm thấy Table được khai báo trong Entity {0}")] public const string CORE_1 = "CORE_1";
        [Label("Không tìm thấy Key được khai báo trong Entity {0}")] public const string CORE_2 = "CORE_2";
        [Label("Bạn không có quyền chỉnh sửa theo dõi này")] public const string CORE_3 = "CORE_3";
        [Label("Bạn không thể cập nhật bản tin lịch sử")] public const string CORE_4 = "CORE_4";
        [Label("Vui lòng chọn dịch vụ cần gán quyền")] public const string CORE_5 = "CORE_5";
        [Label("Không tìm thấy người được phân quyền")] public const string CORE_6 = "CORE_6";
        [Label("Không thể phân quyền cho quản trị")] public const string CORE_7 = "CORE_7";
        [Label("Tài khoản này đã bị khóa vì đã đăng nhập không đúng mật khẩu quá 5 lần")] public const string CORE_8 = "CORE_8";
        [Label("Công ty di chuyển tới không phù hợp")] public const string CORE_9 = "CORE_9";
        [Label("Bạn đang đăng nhập tài khoản này rồi")] public const string CORE_10 = "CORE_10";
        [Label("Người dùng di chuyển tới không phù hợp")] public const string CORE_11 = "CORE_11";
        [Label("Người dùng di chuyển tới không phù hợp với Công ty di chuyển tới")] public const string CORE_12 = "CORE_12";
        [Label("Người dùng di chuyển đến đã đăng xuất")] public const string CORE_13 = "CORE_13";
        [Label("Công ty không phù hợp với công ty của người dùng hiện tại")] public const string CORE_14 = "CORE_14"; //
        [Label("Bạn không có quyền thao tác chức năng này")] public const string CORE_15 = "CORE_15";
        [Label("Thông tin đã được thay đổi. Vui lòng tải lại dữ liệu trước khi cập nhật")] public const string CORE_16 = "CORE_16";
        [Label("Bạn không có quyền truy cập vào chức năng {0}")] public const string CORE_17 = "CORE_17_{0}";
        [Label("Không thể cập nhật do {0} {1} đã được sử dụng tại {2}")] public const string CORE_18 = "CORE_18_{0}_{1}_{2}"; //
        [Label("Không thể cập nhật do {0} đã được sử dụng tại {1}")] public const string CORE_19 = "CORE_19_{0}_{1}";
        [Label("Không thể xóa do {0} {1} đã được sử dụng tại {2}")] public const string CORE_20 = "CORE_20_{0}_{1}_{2}";
        [Label("Không thể xóa do {0} đã được sử dụng tại {1}")] public const string CORE_21 = "CORE_21_{0}_{1}";
        [Label("Không thể xóa do {0} {1} đã có bản ghi tham chiếu")] public const string CORE_22 = "CORE_22_{0}_{1}";
        [Label("Không thể xóa do {0} đã có bản ghi tham chiếu")] public const string CORE_23 = "CORE_23_{0}";
        [Label("Bảng tin này đang có dữ liệu nên không thể xóa")] public const string CORE_24 = "CORE_24";
        [Label("Dữ liệu {0} dòng thứ {1} đã trung với dòng thứ {2}")] public const string CORE_25 = "CORE_25_{0}_{1}_{2}";
        [Label("Token không có hiệu lực")] public const string CORE_26 = "CORE_26";
        [Label("Không có Token được tìm thấy")] public const string CORE_27 = "CORE_27";
        [Label("Dữ liệu không hợp lệ")] public const string CORE_28 = "CORE_28";
        [Label("Không tìm thấy nhân viên {0}")] public const string CORE_29 = "CORE_29";
        [Label("Bản ghi không tồn tại")] public const string CORE_30 = "CORE_30";
        [Label("Không có dữ liệu tại thời điểm này")] public const string CORE_31 = "CORE_31";
        [Label("Bạn không thể chỉnh sửa công ty của chính mình. Vui lòng liên hệ nhà cung cấp")] public const string CORE_32 = "CORE_32";
        [Label("Bạn chưa được bổ nhiệm chức vụ nào.")] public const string CORE_33 = "CORE_33";
        #endregion
        #region OrderBy
        public const string ASC = "asc";
        public const string DESC = "desc";
        #endregion
        #region Message
        [Label("{0} thành công")] public const string MC1   = "MC1_{0}";
        [Label("Cảnh báo {0}")]   public const string MC121 = "MC121_{0}";
        [Label("Thông báo {0}")]  public const string MC131 = "MC131_{0}";
        [Label("{0} đã gặp lỗi")] public const string MC14  = "MC14_{0}";

        [Label("{0} đã được {1} thành công")] public const string MC2 = "MC2_{0}_{1}";
        [Label("Bạn không có quyền để thực hiện {0}")] public const string MC3 = "MC3_{0}";
        
        [Label("Không tìm thấy {0}")] public const string MC5 = "MC5_{0}";
        [Label("Không tìm thấy dữ liệu phù hợp với yêu cầu của bạn")] public const string MC8 = "MC8";
        [Label("Không tìm thấy đối tượng {0}")] public const string MC8_1 = "MC8_{0}";

        [Label("{0} yêu cầu phải nhập")] public const string MB1 = "MB1{0}";
        [Label("Vui lòng chọn {0}")] public const string MB2 = "MB2{0}";
        [Label("{0} phải có giá trị")] public const string MB3 = "MB3{0}";
        [Label("{0} phải có giá trị nếu {1} có giá trị")] public const string MB4 = "MB4{0}_{1}";
        [Label("{0} có giá trị không hợp lệ")] public const string MB5 = "MB5{0}";
        [Label("{0} phải lớn hơn 0")] public const string MB6 = "MB6{0}";
        [Label("{0} phải nhỏ hơn hoặc bằng {1}")] public const string MB7 = "MB7{0}{1}";
        [Label("{0} phải lớn hơn hoặc bằng 0")] public const string MB8 = "MB8{0}";
        [Label("{0} không đúng định dạng email")] public const string MB10 = "MB10{0}";
        [Label("{0} phải lớn hơn {1}")] public const string MB11 = "MB11_{0}_{1}";
        [Label("{0} phải lớn hơn hoặc bằng {1}")] public const string MB12 = "MB12_{0}_{1}";
        [Label("{0} phải lớn hơn {1} và nhỏ hơn {2}")] public const string MB13 = "MB13_{0}_{1}_{2}";
        [Label("{0} không đúng định dạng")] public const string MB14 = "MB14{0}";
        [Label("{0} không được chứa các khoảng trắng liên tiếp")] public const string MB15 = "MB15{0}";
        [Label("{0} không được chứa ký tự đặc biệt/có dấu")] public const string MB16 = "MB16{0}";
        [Label("{0} không được bằng {1}")] public const string MB17 = "MB17{0}_{1}";
        [Label("{0} không được lớn hơn {1}")] public const string MB18 = "MB18_{0}_{1}";
        [Label("{0} phải nhỏ hơn {1} ký tự")] public const string MB19 = "MB19_{0}_{1}";
        [Label("{0} phải lớn hơn {1} ký tự")] public const string MB20 = "MB20_{0}_{1}";
        [Label("{0} phải từ {1} đến {2} ký tự")] public const string MB21 = "MB21_{0}_{1}_{2}";
        [Label("{0} không đúng định dạng giờ")] public const string MB22 = "MB22_{0}";
        [Label("{0} không đúng định dạng ngày")] public const string MB23 = "MB23_{0}";
        [Label("{0} phải là số nguyên và nhỏ hơn {1}")] public const string MB24 = "MB24_{0}_{1}";
        [Label("{0} phải lớn hơn ngày hiện tại")] public const string MB25 = "MB25_{0}";
        [Label("{0} không hợp lệ, phải gồm 6 ký tự trở lên")] public const string MB26 = "MB26_{0}";
        [Label("{0} không phải là biểu thức toán học hợp lệ")] public const string MB27 = "MB27_{0}";

        [Label("Số lượng người dùng đã vượt quá quy định của hợp đồng. Vui lòng liên hệ với nhà cung cấp.")] public const string M92 = "M92";

        [Label("Vui lòng nhập mật khẩu")] public const string PasswordIsRequired = "PasswordIsRequired";
        [Label("Công ty này đã có quản trị")] public const string CompanyExistedAdmin = "CompanyExistedAdmin";
        [Label("Công ty không hợp lệ")] public const string CompanyInValid = "CompanyInValid";

        [Label("{0} đã tồn tại")] public const string MS33 = "MS33{0}";
        [Label("{0} đã trùng nhau")] public const string MS34 = "MS34{0}";

        [Label("Cập nhật cấu hình {0} thành công")] public const string MS65 = "MS65{0}";
        [Label("Bạn không có quyền cập nhật cấu hình {0}")] public const string MS66 = "MS66{0}";
        [Label("Cập nhật không đúng người dùng hiện thời")] public const string MS67 = "MS67";
        [Label("Mật khẩu nhập lại chưa trùng khớp")] public const string MS68 = "MS68";
        [Label("Mật khẩu cũ không đúng")] public const string MS69 = "MS69";
        [Label("Mật khẩu <b>{0}</b> quá yếu. Vui lòng chọn mật khẩu khác")] public const string MS70 = "MS70{0}";

        [Label("Bạn không có quyền sửa nhãn {0}")] public const string MS87 = "MS87{0}";
        [Label("Bạn không thể thay đổi Công ty")] public const string MS89 = "MS89";
        [Label("Bạn không có quyền chỉnh sửa quyền cho tài khoản {0}")] public const string MS110 = "MS110{0}";
        [Label("Bạn không thể cập nhật quyền cho chính mình")] public const string MS111 = "MS111";
        [Label("Bạn không có quyền để thể thực hiện {0}")] public const string MS1111 = "MS1111_{0}";

        [Label("Mật khẩu không chính xác. Vui lòng thử lại!!!")] public const string MS142 = "MS142";
        [Label("Tài khoản này đã bị khóa vì đã đăng nhập không đúng mật khẩu quá {0} lần")] public const string MS143 = "MS143";
        [Label("Tài khoản không hợp lệ. Bạn còn {0} lần đăng nhập")] public const string MS144 = "MS144";

        [Label("Tài khoản không hợp lệ.")] public const string MS146 = "MS146";
        [Label("Email của tài khoản không hợp lệ. Bạn vui lòng liên hệ với quản lý!")] public const string MS147 = "MS147";
        [Label("Bạn đã gửi yêu cầu lấy lại mật khẩu. Vui lòng kiểm tra mail!")] public const string MS148 = "MS148";
        #endregion
        #region Admin
        [Label("Không thể cập nhật thông báo này. Vì đây là thông báo được tạo tự động")] public const string M11 = "M11";
        [Label("Không thể xóa thông báo này. Vì đây là thông báo được tạo tự động")] public const string M12 = "M12";
        #endregion

        protected static Dictionary<string, LabelAttribute> GetLabelsHelper() => typeof(Const).GetFields().Select(f =>
        {
            var attrs = f.GetCustomAttributes(true);
            if (attrs.Length == 0) return null;

            var la = attrs[0] as LabelAttribute;
            la.Code = f.Name;

            return new { f, la };
        })
        .Where(fla => fla != null)
        .ToDictionary(fla => fla.f.GetValue(null).ToString(), fla => fla.la);
        public static Dictionary<string, LabelAttribute> Data = GetLabelsHelper();
        public class LabelAttribute : Attribute, ILabel
        {
            public LabelAttribute(string value) => Value = value;
            public string Value { private set; get; }
            public string Code { set; get; }
        }
    }

    public class Throw
    {
        public static void Require(string field)                         => throw new Error(Const.MB1, field);
        public static void PleaseSelect(string field)                    => throw new Error(Const.MB2, field);
        public static void NotFound(string field)                        => throw new Error(Const.MC5, field);
        public static void NotValid(string field)                        => throw new Error(Const.MB5, field);
        public static void MustGreater(string fieldFrom, string fieldTo) => throw new Error(Const.MB7, fieldTo, fieldFrom);
        public static void CannotDoBecauseHasnotPer(string action)       => throw new Error(Const.MS1111, action);
    }
}