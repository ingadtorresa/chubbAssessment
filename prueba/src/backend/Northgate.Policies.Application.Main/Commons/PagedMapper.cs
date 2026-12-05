using Northgate.Policies.Application.DTO;
using Northgate.Policies.Transversal.Common;

namespace Northgate.Policies.Application.Main.Commons
{
    internal static class PagedMapper
    {
        public static PagedResultDto<TOut> ToDto<TIn, TOut>(PagedResult<TIn> page, Func<TIn, TOut> map) => new()
        {
            Items = page.Items.Select(map).ToList(),
            Page = page.Page,
            PageSize = page.PageSize,
            TotalCount = page.TotalCount,
            TotalPages = page.TotalPages
        };
    }
}
