using Core.Attributes.Validators;

namespace Core.Business.Entities
{
    public partial class Company
    {
        public partial class Config
        {
            public partial class Item
            {
                [Config                   ("Tên Công ty",       Tab = Tab.Printer), ValidatorLength(Max = 100)] public string CompanyName   { set; get; }
                [Config                   ("Địa chỉ",           Tab = Tab.Printer), ValidatorLength(Max = 150)] public string Address       { set; get; }
                [Config                   ("Số điện thoại",     Tab = Tab.Printer), ValidatorLength(Max = 15) ] public string Phone         { set; get; }
                [Config                   ("Hotline",           Tab = Tab.Printer), ValidatorLength(Max = 15) ] public string Hotline       { set; get; }
                [Config                   ("Logo",              Tab = Tab.Printer), ValidatorLength(Max = 15) ] public string Logo          { set; get; }
                [ConfigFile               ("Banner chân trang", Tab = Tab.Printer)                            ] public string BannerFooter  { set; get; }
                [Config                   ("Độ rộng Logo",      Tab = Tab.Printer, Unit = "px")               ] public int    LogoWidth     { set; get; }
                [ConfigCanCopy, Config    ("Lời cảm ơn",        Tab = Tab.Printer)                            ] public string ThankMsg      { set; get; }
                [ConfigCanCopy, ConfigFile("Mẫu xuất excel",    Tab = Tab.Printer)                            ] public string TemplateExcel { set; get; }
            }
        }
    }
}