using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using FirstBlazorProject.Client.Models;
using System.Linq;

namespace FirstBlazorProject.Client.Services
{
    public class TaskService : ITaskService
    {
        private readonly HttpClient _http;
        private readonly string apiBase = "http://localhost:3000";

        public TaskService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<TaskModel>> GetAllAsync()
        {
            return await _http.GetFromJsonAsync<List<TaskModel>>($"{apiBase}/tasks");
        }

        public async Task<TaskModel> GetByIdAsync(int id)
        {
            return await _http.GetFromJsonAsync<TaskModel>($"{apiBase}/tasks/{id}");
        }

        public async Task<TaskModel> CreateAsync(TaskModel model)
        {
            // Handle missing or invalid ID
            if (model.Id == 0)
            {
                var all = await GetAllAsync();
                int nextId = all.Any() ? all.Max(t => int.Parse(t.Id.ToString())) + 1 : 1;
                model.Id = nextId;
            }

            var response = await _http.PostAsJsonAsync($"{apiBase}/tasks", model);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<TaskModel>();
        }

        public async Task<TaskModel> UpdateAsync(TaskModel model)
        {
            var response = await _http.PutAsJsonAsync($"{apiBase}/tasks/{model.Id}", model);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<TaskModel>();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var response = await _http.DeleteAsync($"{apiBase}/tasks/{id}");
            return response.IsSuccessStatusCode;
        }
    }
}
