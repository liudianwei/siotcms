using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CMS.Plugin.Interaction.Models;

namespace CMS.Plugin.Interaction.Services;

public class InMemoryTaskStorageService : ITaskStorageService
{
	private readonly ConcurrentDictionary<string, TaskList> _taskLists = new ConcurrentDictionary<string, TaskList>();

	public Task<TaskList> CreateTaskListAsync(string name, string? description = null)
	{
		TaskList taskList = new TaskList
		{
			Id = Guid.NewGuid().ToString(),
			Name = name,
			Description = description
		};
		_taskLists[taskList.Id] = taskList;
		return Task.FromResult(taskList);
	}

	public Task<TaskList?> GetTaskListAsync(string listId)
	{
		_taskLists.TryGetValue(listId, out TaskList value);
		return Task.FromResult(value);
	}

	public Task<List<TaskList>> GetAllTaskListsAsync()
	{
		return Task.FromResult(_taskLists.Values.ToList());
	}

	public Task<bool> DeleteTaskListAsync(string listId)
	{
		TaskList value;
		return Task.FromResult(_taskLists.TryRemove(listId, out value));
	}

	public Task<TodoTask> AddTaskAsync(string listId, string content, TaskPriority priority = TaskPriority.Medium)
	{
		if (!_taskLists.TryGetValue(listId, out TaskList value))
		{
			throw new ArgumentException("Task list '" + listId + "' not found");
		}
		TodoTask todoTask = new TodoTask
		{
			Id = Guid.NewGuid().ToString(),
			Content = content,
			Priority = priority
		};
		value.Tasks.Add(todoTask);
		value.UpdatedAt = DateTime.UtcNow;
		return Task.FromResult(todoTask);
	}

	public Task<TodoTask?> GetTaskAsync(string listId, string taskId)
	{
		if (!_taskLists.TryGetValue(listId, out TaskList value))
		{
			return Task.FromResult<TodoTask>(null);
		}
		return Task.FromResult(value.Tasks.FirstOrDefault((TodoTask t) => t.Id == taskId));
	}

	public Task<List<TodoTask>> GetTasksAsync(string listId, TodoTaskStatus? status = null)
	{
		if (!_taskLists.TryGetValue(listId, out TaskList value))
		{
			return Task.FromResult(new List<TodoTask>());
		}
		return Task.FromResult(status.HasValue ? value.Tasks.Where((TodoTask t) => t.Status == status.Value).ToList() : value.Tasks.ToList());
	}

	public Task<TodoTask?> UpdateTaskAsync(string listId, string taskId, string? content = null, TodoTaskStatus? status = null, TaskPriority? priority = null, string? notes = null)
	{
		if (!_taskLists.TryGetValue(listId, out TaskList value))
		{
			return Task.FromResult<TodoTask>(null);
		}
		TodoTask todoTask = value.Tasks.FirstOrDefault((TodoTask t) => t.Id == taskId);
		if (todoTask == null)
		{
			return Task.FromResult<TodoTask>(null);
		}
		if (content != null)
		{
			todoTask.Content = content;
		}
		if (status.HasValue)
		{
			todoTask.Status = status.Value;
			if (status == TodoTaskStatus.Completed)
			{
				todoTask.CompletedAt = DateTime.UtcNow;
			}
		}
		if (priority.HasValue)
		{
			todoTask.Priority = priority.Value;
		}
		if (notes != null)
		{
			todoTask.Notes = notes;
		}
		todoTask.UpdatedAt = DateTime.UtcNow;
		value.UpdatedAt = DateTime.UtcNow;
		return Task.FromResult(todoTask);
	}

	public Task<bool> DeleteTaskAsync(string listId, string taskId)
	{
		if (!_taskLists.TryGetValue(listId, out TaskList value))
		{
			return Task.FromResult(result: false);
		}
		TodoTask todoTask = value.Tasks.FirstOrDefault((TodoTask t) => t.Id == taskId);
		if (todoTask == null)
		{
			return Task.FromResult(result: false);
		}
		value.Tasks.Remove(todoTask);
		value.UpdatedAt = DateTime.UtcNow;
		return Task.FromResult(result: true);
	}
}
