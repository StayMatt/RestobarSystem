using RestobarApi.DTOs.Pedido;

namespace RestobarApi.Services.Interfaces
{
    public interface IPedidoService
    {
        Task<object> AbrirMesaAsync(AperturaMesaDTO request);
        Task<object> EnviarComandaAsync(EnviarComandaDTO request);
        Task<IEnumerable<PendienteKDSDTO>> GetPendientesPorAreaAsync(string area);
        Task CambiarEstadoPreparacionAsync(int id, string nuevoEstado);
        Task<object> GetCuentaAsync(int id);
        Task<IEnumerable<PendienteKDSDTO>> GetListosPorPedidoAsync(int pedidoId);
        Task<object> CerrarPedidoAsync(int id, CierrePedidoDTO request);
    }
}
