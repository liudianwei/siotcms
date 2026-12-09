using System;
using SYC.SIOT.Client.Model;

namespace CMS.Plugin.Variable.Models;

/// <summary>
/// 变量诊断结果
/// </summary>
public class TagDiagnosisInfoDto
{
	/// <summary>
	/// 变量id
	/// </summary>
	public int Id { get; set; }

	/// <summary>
	/// 变量名
	/// </summary>
	public string Name { get; set; }

	/// <summary>
	/// 诊断信息
	/// </summary>
	public SiotTagDiagnosisInfo[] DiagnosisInfos { get; set; } = Array.Empty<SiotTagDiagnosisInfo>();
}
