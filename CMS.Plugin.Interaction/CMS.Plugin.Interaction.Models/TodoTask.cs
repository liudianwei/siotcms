using System;
using System.Collections.Generic;

namespace CMS.Plugin.Interaction.Models;

public class TodoTask
{
	public string? Id { get; init; }

	public string? Content { get; set; }

	public TodoTaskStatus Status { get; set; }

	public TaskPriority Priority { get; set; } = TaskPriority.Medium;

	public DateTime CreatedAt { get; init; } = DateTime.UtcNow;

	public DateTime? UpdatedAt { get; set; }

	public DateTime? CompletedAt { get; set; }

	public string? Notes { get; set; }

	public List<string> Tags { get; set; } = new List<string>();

	public string? AssignedTo { get; set; }
}
