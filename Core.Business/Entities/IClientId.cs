namespace Core.Business.Entities
{
    public interface IClientId
    {
        /// <summary>
        /// Id của client
        /// Ví dụ trong trường hợp máy kết nối tới Plc: MachineId
        /// </summary>
        int ClientId { get; set; }
    }
}
