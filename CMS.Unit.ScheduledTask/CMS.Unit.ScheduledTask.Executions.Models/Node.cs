using System.Collections.Generic;

namespace CMS.Unit.ScheduledTask.Executions.Models;

public class Node
{
	public string Class { get; set; }

	public List<Node> Children { get; set; }

	public string Id { get; set; }

	public string? Method { get; set; }

	public List<Argument>? Arguments { get; set; }

	public string? Name { get; set; }

	public string? Expression { get; set; }

	public List<Node>? ElseIfList { get; set; }

	public Node? Else { get; set; }

	public List<Node>? CaseList { get; set; }

	public Node? Default { get; set; }
}
