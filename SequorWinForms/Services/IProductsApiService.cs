using SequorWinForms.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SequorWinForms.Services
{
    public interface IProductionsApiService
    {
        Task<GetProductionResponse?> GetProductsAsync(CancellationToken ct = default);
        Task<SetProductionResponse?> CreateProductAsync(SetProductionResponse request, CancellationToken ct = default);
    }

}
