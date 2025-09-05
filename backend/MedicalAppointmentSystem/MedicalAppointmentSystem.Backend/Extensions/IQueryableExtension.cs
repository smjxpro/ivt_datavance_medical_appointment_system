using MedicalAppointmentSystem.Backend.Domain.Types;
using Microsoft.EntityFrameworkCore;

namespace MedicalAppointmentSystem.Backend.Extensions;

public static class IQueryableExtension
{
    public static async Task<PagedList<T>> ToPagedListAsync<T>(this IQueryable<T> query, int? page, int? size)
    {
        int pageNumber = page ?? 1;
        int pageSize = size ?? 10;

        var items = await query
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedList<T>
        {
            Page = pageNumber,
            Size = pageSize,
            TotalItems = await query.CountAsync(),
            Items = items
        };
    }
}