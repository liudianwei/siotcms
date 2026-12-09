using CMS.Unit.Connection.Models.Enums;

namespace CMS.Plugin.Connection.Models;

public record Filter(string Field, LogicalOperatorType OperatorType, string? Operand, bool IsVariable);
