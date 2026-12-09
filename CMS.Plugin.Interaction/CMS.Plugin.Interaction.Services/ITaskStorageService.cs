using System.Collections.Generic;
using System.Threading.Tasks;
using CMS.Plugin.Interaction.Models;

namespace CMS.Plugin.Interaction.Services;

public interface ITaskStorageService
{
	Task<TaskList> CreateTaskListAsync(string name, string? description = null);

	Task<TaskList?> GetTaskListAsync(string listId);

	Task<List<TaskList>> GetAllTaskListsAsync();

	Task<bool> DeleteTaskListAsync(string listId);

	Task<TodoTask> AddTaskAsync(string listId, string content, TaskPriority priority = TaskPriority.Medium);

	Task<TodoTask?> GetTaskAsync(string listId, string taskId);

	Task<List<TodoTask>> GetTasksAsync(string listId, TodoTaskStatus? status = null);

	Task<TodoTask?> UpdateTaskAsync(string listId, string taskId, string? content = null, TodoTaskStatus? status = null, TaskPriority? priority = null, string? notes = null);

	Task<bool> DeleteTaskAsync(string listId, string taskId);
}
