using System;
using System.Collections.Generic;
using System.Linq;
using RMS.Web.Models;

namespace RMS.Web.Helpers
{
    public static class PaginationHelper
    {
        public static (List<T> Items, PaginationViewModel Pagination) Paginate<T>(
            IEnumerable<T> source,
            int page = 1,
            int pageSize = 12,
            string accentColor = "blue",
            string pageParamName = "page")
        {
            var list = source as IList<T> ?? source.ToList();
            int totalItems = list.Count;
            if (pageSize < 1) pageSize = 12;

            int totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);
            if (totalPages < 1) totalPages = 1;
            if (page < 1) page = 1;
            if (page > totalPages) page = totalPages;

            var items = list.Skip((page - 1) * pageSize).Take(pageSize).ToList();
            var pagination = new PaginationViewModel
            {
                CurrentPage = page,
                TotalPages = totalPages,
                TotalItems = totalItems,
                PageSize = pageSize,
                AccentColor = accentColor,
                PageParamName = pageParamName
            };

            return (items, pagination);
        }
    }
}
