using System.Threading.Tasks;
using PostService.WinClient.Dtos;

namespace PostService.WinClient.Clients
{
    /// <summary>
    /// Контракт клієнта REST API поштового сервісу.
    /// </summary>
    public interface IMailApiClient
    {
        /// <summary>Базова URL-адреса серверного API.</summary>
        string ServerAddress { get; set; }

        /// <summary>Отримати масив усіх поштових відправлень.</summary>
        Task<ShipmentDto[]> FetchAllShipmentsAsync();

        /// <summary>Отримати окреме відправлення за ідентифікатором.</summary>
        Task<ShipmentDto> FetchShipmentAsync(int shipmentId);

        /// <summary>Створити нове відправлення на сервері.</summary>
        Task<ShipmentDto> AddShipmentAsync(ShipmentDto dto);

        /// <summary>Оновити існуюче відправлення.</summary>
        Task<ShipmentDto> ModifyShipmentAsync(int shipmentId, ShipmentDto dto);

        /// <summary>Видалити відправлення за ідентифікатором.</summary>
        Task RemoveShipmentAsync(int shipmentId);
    }
}
