using SequorWinForms.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SequorWinForms.Services
{
    public interface IOrdersApiService
    {
        Task<GetOrdersResponse?> GetOrdersAsync(CancellationToken ct = default);
        Task<SetProductionResponse?> SetProductionAsync(SetProductionRequest request, CancellationToken ct = default);
        Task<GetProductionResponse?> GetProductionAsync(string email, CancellationToken ct = default);
    }   

}
