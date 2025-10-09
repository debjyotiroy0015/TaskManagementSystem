using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using TaskManagementSystem.Application.DTOs;
using TaskManagementSystem.Application.Interfaces;
using TaskManagementSystem.Domain.Entities;
using TaskManagementSystem.Infrastructure.Persistence;

namespace TaskManagementSystem.Infrastructure.Repositories
{
    public class TaskItemRepository : GenericRepository<TaskItem>, ITaskItemRepository
    {
        public TaskItemRepository(AppDbContext context) : base(context) { }

        // Fetch all tasks for a specific user
        public async Task<IEnumerable<TaskItem>> GetByUserIdAsync(int userId)
        {
            return await _dbSet
                .Where(t => t.UserId == userId)
                .ToListAsync();
        }
        public async Task<PagedResult<TaskItem>> GetFilteredTasksAsync(int userId, TaskQueryParameters query)
        {
            IQueryable<TaskItem> tasks = _dbSet.AsQueryable().Where(t => t.UserId == userId);

            // 🔍 Search (title or description)
            if (!string.IsNullOrWhiteSpace(query.Search))
                tasks = tasks.Where(t => t.Title.Contains(query.Search) || t.Description.Contains(query.Search));

            // 🏷️ Filter by Status
            if (!string.IsNullOrWhiteSpace(query.Status))
                tasks = tasks.Where(t => t.Status == query.Status);

            // ⚡ Dynamic Sorting
            if (!string.IsNullOrEmpty(query.SortBy))
            {
                // Check if property exists
                var parameter = Expression.Parameter(typeof(TaskItem), "t");
                var property = typeof(TaskItem).GetProperty(query.SortBy,
                    System.Reflection.BindingFlags.IgnoreCase |
                    System.Reflection.BindingFlags.Public |
                    System.Reflection.BindingFlags.Instance);

                if (property != null)
                {
                    var propertyAccess = Expression.MakeMemberAccess(parameter, property);
                    var orderByExp = Expression.Lambda(propertyAccess, parameter);

                    string method = query.Descending ? "OrderByDescending" : "OrderBy";
                    var resultExp = Expression.Call(typeof(Queryable), method,
                        new Type[] { typeof(TaskItem), property.PropertyType },
                        tasks.Expression, Expression.Quote(orderByExp));

                    tasks = tasks.Provider.CreateQuery<TaskItem>(resultExp);
                }
            }

            // 📄 Pagination
            var totalCount = await tasks.CountAsync();
            var items = await tasks
                .Skip((query.Page - 1) * query.PageSize)
                .Take(query.PageSize)
                .ToListAsync();

            return new PagedResult<TaskItem>(items, totalCount, query.Page, query.PageSize);
        }
    }
}
