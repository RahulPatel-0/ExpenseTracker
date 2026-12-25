using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Data
{
    public interface IDapperHelper
    {
        Task<T?> QuerySingleOrDefaultAsync<T>(string storedProcedure, Object? parameters = null);
        Task<IEnumerable<T>> QueryAsync<T>(string storedProcedure, Object? parameters = null);
        Task<int> ExecuteAsync(string storedProcedure, Object? parameters = null);
        Task<T?> ExecuteScalarAsync<T>(string storedProcedure, Object? parameters = null);

    }
}
