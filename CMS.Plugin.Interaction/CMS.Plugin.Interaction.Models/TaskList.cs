using System;
using System.Collections.Generic;

namespace CMS.Plugin.Interaction.Models;

public class TaskList
{
	public string? Id { get; init; }

	public string? Name { get; set; }

	public string? Description { get; set; }

	public List<TodoTask> Tasks { get; set; } = new List<TodoTask>();

	public DateTime CreatedAt { get; init; } = DateTime.UtcNow;

	public DateTime? UpdatedAt { get; set; }
}
