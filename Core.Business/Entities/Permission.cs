using Core.Web;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Core.Business.Entities
{
    public partial class Per
    {
        #region Quản lý tài khoản đăng nhập
        [Per("Xem")]           public const int P_10 = 10;
        [Per("Thêm mới")]      public const int P_11 = 11;
        [Per("Cập nhật")]      public const int P_12 = 12;
        [Per("Xóa")]           public const int P_13 = 13;
        [Per("Reset Login")]   public const int P_14 = 14;
        [Per("Thay thế")]      public const int P_15 = 15;
        [Per("Xem chi nhánh")] public const int P_16 = 16;
        #endregion

        #region Quản lý công ty
        [Per("Xem")]      public const int P_20 = 20;
        [Per("Thêm mới")] public const int P_21 = 21;
        [Per("Cập nhật")] public const int P_22 = 22;
        [Per("Xóa")]      public const int P_23 = 23;
        #endregion

        #region Cấu hình công ty
        [Per("Xem")] public const int P_30 = 30;
        #endregion

        #region Thông báo
        [Per("Xem")]      public const int P_40 = 40;
        [Per("Thêm mới")] public const int P_41 = 41;
        [Per("Cập nhật")] public const int P_42 = 42;
        [Per("Xóa")]      public const int P_43 = 43;
        #endregion

        #region Gói quyền
        [Per("Xem")]        public const int P_50 = 50;
        [Per("Thêm mới")]   public const int P_51 = 51;
        [Per("Cập nhật")]   public const int P_52 = 52;
        [Per("Xóa")]        public const int P_53 = 53;
        [Per("Phân quyền")] public const int P_54 = 54;
        #endregion

        #region Tổ chức phòng ban
        [Per("Xem")]        public const int P_60 = 60;
        [Per("Thêm mới")]   public const int P_61 = 61;
        [Per("Cập nhật")]   public const int P_62 = 62;
        [Per("Xóa")]        public const int P_63 = 63;
        #endregion

        #region Chi nhánh
        [Per("Xem")]        public const int P_70 = 70;
        [Per("Thêm mới")]   public const int P_71 = 71;
        [Per("Cập nhật")]   public const int P_72 = 72;
        [Per("Xóa")]        public const int P_73 = 73;
        [Per("Quản lý")]    public const int P_74 = 74;
        #endregion

        #region Chức vụ
        [Per("Xem")]        public const int P_80 = 80;
        [Per("Thêm mới")]   public const int P_81 = 81;
        [Per("Cập nhật")]   public const int P_82 = 82;
        [Per("Xóa")]        public const int P_83 = 83;
        [Per("Phân quyền")] public const int P_84 = 84;
        #endregion

        #region Bổ nhiệm chức vụ
        [Per("Xem")]        public const int P_90 = 90;
        [Per("Thêm mới")]   public const int P_91 = 91;
        [Per("Cập nhật")]   public const int P_92 = 92;
        [Per("Xóa")]        public const int P_93 = 93;
        #endregion

        #region Báo cáo người dùng
        [Per("Xem")] public const int P_100 = 100;
        [Per("Xem")] public const int P_101 = 101;
        #endregion

        #region Cấu hình chung
        [Per("Xem")] public const int P_102 = 102;
        #endregion

        #region Mật khẩu yếu
        [Per("Xem")]        public const int P_110 = 110;
        [Per("Thêm mới")]   public const int P_111 = 111;
        [Per("Cập nhật")]   public const int P_112 = 112;
        [Per("Xóa")]        public const int P_113 = 113;
        #endregion

        #region Quản lý Link thư viện
        [Per("Xem")]        public const int P_120 = 120;
        [Per("Thêm mới")]   public const int P_121 = 121;
        [Per("Cập nhật")]   public const int P_122 = 122;
        [Per("Xóa")]        public const int P_123 = 123;
        #endregion

        #region Thêm sửa xóa công ty dùng dịch vụ
        [Per("Xem")]        public const int P_130 = 130;
        [Per("Thêm mới")]   public const int P_131 = 131;
        [Per("Cập nhật")]   public const int P_132 = 132;
        [Per("Xóa")]        public const int P_133 = 133;
        #endregion

        #region Thêm sửa xóa loại tiền
        [Per("Xem")]        public const int P_140 = 140;
        [Per("Thêm mới")]   public const int P_141 = 141;
        [Per("Cập nhật")]   public const int P_142 = 142;
        [Per("Xóa")]        public const int P_143 = 143;
        #endregion

        #region Thêm sửa xóa tỉ giá
        [Per("Xem")]        public const int P_150 = 150;
        [Per("Thêm mới")]   public const int P_151 = 151;
        [Per("Cập nhật")]   public const int P_152 = 152;
        [Per("Xóa")]        public const int P_153 = 153;
        #endregion

        #region Quản lý tài khoản kế toán
        [Per("Xem")]        public const int P_160 = 160;
        [Per("Thêm mới")]   public const int P_161 = 161;
        [Per("Cập nhật")]   public const int P_162 = 162;
        [Per("Xóa")]        public const int P_163 = 163;
        #endregion

        #region Quản lý nhóm đối tác
        [Per("Xem")]        public const int P_170 = 170;
        [Per("Thêm mới")]   public const int P_171 = 171;
        [Per("Cập nhật")]   public const int P_172 = 172;
        [Per("Xóa")]        public const int P_173 = 173;
        #endregion

        #region Quản lý nguồn đối tác
        [Per("Xem")]        public const int P_180 = 180;
        [Per("Thêm mới")]   public const int P_181 = 181;
        [Per("Cập nhật")]   public const int P_182 = 182;
        [Per("Xóa")]        public const int P_183 = 183;
        #endregion

        #region Quản lý loại đối tác
        [Per("Xem")]        public const int P_190 = 190;
        [Per("Thêm mới")]   public const int P_191 = 191;
        [Per("Cập nhật")]   public const int P_192 = 192;
        [Per("Xóa")]        public const int P_193 = 193;
        #endregion

        #region Quản lý đối tác
        [Per("Xem")]        public const int P_200 = 200;
        [Per("Thêm mới")]   public const int P_201 = 201;
        [Per("Cập nhật")]   public const int P_202 = 202;
        [Per("Xóa")]        public const int P_203 = 203;
        #endregion

        #region Quản lý tài khoản quỹ
        [Per("Xem")]        public const int P_210 = 210;
        [Per("Thêm mới")]   public const int P_211 = 211;
        [Per("Cập nhật")]   public const int P_212 = 212;
        [Per("Xóa")]        public const int P_213 = 213;
        #endregion
    }

    public partial class Per
    {
        protected static List<PerAttribute> GetPermissions() => typeof(Per).GetFields().Select(f =>
        {
            var attrs = f.GetCustomAttributes(true);
            if (attrs.Length == 0) return null;

            var pa = attrs[0] as PerAttribute;
            pa.PermissionId = Convert.ToInt32(f.GetValue(null));
            return pa;
        }).Where(pa => pa != null).ToList();
        public static List<PerAttribute> List = GetPermissions();
        public static List<PerAttribute> ListOfMobile => List.Where(p => p.Mobile).ToList();

        public static List<int> Full = new List<int> { 0 };
    }

    [AttributeUsage(AttributeTargets.Field)]
    public class PerAttribute : Attribute
    {
        public PerAttribute(string name) => Name = name;

        public int         PermissionId { set; get; }
        public SessionType SessionType  { set; get; }
        public bool        Mobile       { set; get; }
        public string      Name         { set; get; }
        public string      Description  { set; get; }
    }
}