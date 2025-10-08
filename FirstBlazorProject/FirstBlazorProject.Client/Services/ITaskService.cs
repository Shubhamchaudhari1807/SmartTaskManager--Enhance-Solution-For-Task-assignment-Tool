using System.Collections.Generic;
using System.Threading.Tasks;
using FirstBlazorProject.Client.Models;

namespace FirstBlazorProject.Client.Services
{
    public interface ITaskService
    {
        Task<List<TaskModel>> GetAllAsync();
        Task<TaskModel> GetByIdAsync(int id);
        Task<TaskModel> CreateAsync(TaskModel model);
        Task<TaskModel> UpdateAsync(TaskModel model);
        Task<bool> DeleteAsync(int id);
    }
}
