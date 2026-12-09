using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Linq.Expressions;
using Ao.Stock.Querying;

namespace CMS.DataPersistence.DynamicExpression.GroupMapScene;

public class GetDataRequestFilters
{
	[DefaultValue(GetDataRequestFilterControls.Equals)]
	public GetDataRequestFilterControls Control { get; set; }

	[DefaultValue(GetDataRequestFilterCombine.None)]
	public GetDataRequestFilterCombine Combine { get; set; }

	public List<object> Values { get; set; }

	public string FieldName { get; set; }

	public List<GetDataRequestFilters> InnerFilters { get; set; }

	public FilterMetadata AsDataFilter(Func<string, Type> typeFetcher, IMethodWrapper wrapper, string alias = null)
	{
		FilterMetadata filterMetadata = new FilterMetadata();
		Fill(filterMetadata, new GetDataRequestFilters[1] { this }, typeFetcher, wrapper, alias);
		return filterMetadata;
	}

	private static string WrapString(IMethodWrapper wrapper, string val)
	{
		if (wrapper == DefaultMethodWrapper.MySql)
		{
			val = val.Replace("\\", "\\\\");
		}
		val = val.Replace("\n", "\\n");
		if (val.Length > 2 && val.StartsWith('\'') && val.EndsWith('\''))
		{
			string text = val.Substring(1, val.Length - 2);
			val = "'" + text.Replace("'", "''") + "'";
		}
		return val;
	}

	private FilterMetadata Fill(FilterMetadata builder, IEnumerable<GetDataRequestFilters> filters, Func<string, Type> typeFetcher, IMethodWrapper wrapper, string alias = null)
	{
		bool flag = wrapper == DefaultMethodWrapper.PostgreSql;
		foreach (GetDataRequestFilters filter in filters)
		{
			string text = ((alias == null) ? wrapper.Quto(filter.FieldName) : (wrapper.Quto(alias) + "." + wrapper.Quto(filter.FieldName)));
			Type type = typeFetcher(filter.FieldName);
			string text2 = CastFieldIfRequired(text, type, wrapper);
			if (filter.Combine == GetDataRequestFilterCombine.Not)
			{
				builder.Add(new UnaryMetadata(filter.Control, ExpressionType.Not));
			}
			if (filter.Control == GetDataRequestFilterControls.Between || filter.Control == GetDataRequestFilterControls.ReBetween)
			{
				BinaryMetadata binaryMetadata = null;
				BinaryMetadata binaryMetadata2 = null;
				if (filter.Values[0] != null)
				{
					binaryMetadata = new BinaryMetadata(new RawMetadata(text2), ExpressionType.GreaterThanOrEqual, ToValueMetadata(wrapper, filter.Values[0]?.ToString(), type));
				}
				if (filter.Values[1] != null)
				{
					binaryMetadata2 = new BinaryMetadata(new RawMetadata(text2), ExpressionType.LessThanOrEqual, ToValueMetadata(wrapper, filter.Values[1]?.ToString(), type));
				}
				if (filter.Control == GetDataRequestFilterControls.ReBetween)
				{
					BinaryMetadata binaryMetadata3 = binaryMetadata;
					binaryMetadata = binaryMetadata2;
					binaryMetadata2 = binaryMetadata3;
				}
				if (binaryMetadata != null && binaryMetadata2 != null)
				{
					builder.Add(new BinaryMetadata(binaryMetadata, ExpressionType.AndAlso, binaryMetadata2));
				}
				else if (binaryMetadata != null || binaryMetadata2 != null)
				{
					builder.Add(binaryMetadata ?? binaryMetadata2);
				}
			}
			else if (filter.Control == GetDataRequestFilterControls.In || filter.Control == GetDataRequestFilterControls.NotIn)
			{
				List<IQueryMetadata> list = new List<IQueryMetadata>(1 + filter.Values.Count)
				{
					new RawMetadata(flag ? (text + "::VARCHAR") : text2)
				};
				bool flag2 = type == typeof(string) || type == typeof(DateTime?) || type == typeof(DateTime);
				foreach (object value in filter.Values)
				{
					string text3 = value?.ToString();
					if (text3 == null)
					{
						list.Add(new RawMetadata("NULL"));
						continue;
					}
					string input = text3;
					input = ((!flag2) ? decimal.Parse(value.ToString()).ToString() : wrapper.WrapValue(input));
					if (flag)
					{
						input += "::VARCHAR";
					}
					list.Add(new RawMetadata(input));
				}
				builder.Add(new MethodMetadata("in", list.ToArray()));
			}
			else if (filter.Control == GetDataRequestFilterControls.Like)
			{
				if (!string.IsNullOrEmpty(filter.Values[0]?.ToString()))
				{
					string text4 = text2;
					if (flag)
					{
						text4 += "::VARCHAR";
					}
					builder.Add(new MethodMetadata("like", new RawMetadata(text4), new ValueMetadata($"%{filter.Values[0]}%")));
				}
			}
			else if (filter.Control == GetDataRequestFilterControls.In)
			{
				builder.Add(new MethodMetadata("in", (from x in filter.Values
					select ToValueMetadata(wrapper, x, type) into x
					where x != null
					select x).ToArray()));
			}
			else if (filter.Control == GetDataRequestFilterControls.NotIn)
			{
				builder.Add(new MethodMetadata("notin", (from x in filter.Values
					select ToValueMetadata(wrapper, x, type) into x
					where x != null
					select x).ToArray()));
			}
			else if (string.IsNullOrEmpty(filter.Values[0]?.ToString()) && (filter.Control == GetDataRequestFilterControls.Equals || filter.Control == GetDataRequestFilterControls.NotEquals))
			{
				builder.Add(new RawMetadata(text + " IS " + ((filter.Control == GetDataRequestFilterControls.Equals) ? string.Empty : "NOT") + " NULL"));
			}
			else
			{
				IQueryMetadata queryMetadata = ToValueMetadata(wrapper, filter.Values[0], type);
				if (queryMetadata != null)
				{
					builder.Add(new BinaryMetadata(new RawMetadata(text2), As(filter.Control), queryMetadata));
				}
			}
			if (filter.InnerFilters != null && filter.InnerFilters.Count != 0)
			{
				Fill(builder, filter.InnerFilters, typeFetcher, wrapper, alias);
			}
		}
		return builder;
	}

	private static IQueryMetadata ToValueMetadata(IMethodWrapper wrapper, object input, Type type)
	{
		if (type == null)
		{
			TypeCode typeCode = Convert.GetTypeCode(input);
			if (typeCode == TypeCode.String || typeCode == TypeCode.Object || typeCode == TypeCode.DateTime)
			{
				return new ValueMetadata(input.ToString());
			}
			return new ValueMetadata(input);
		}
		if (type == typeof(string))
		{
			return new RawMetadata(WrapString(wrapper, wrapper.WrapValue(input?.ToString())));
		}
		if (type == typeof(DateTime) || type == typeof(DateTime?))
		{
			if (DateTime.TryParse(input?.ToString(), out var result))
			{
				return new ValueMetadata(result.ToString("yyyy-MM-dd HH:mm:ss.fff"));
			}
			return null;
		}
		if (type == typeof(decimal))
		{
			if (decimal.TryParse(input?.ToString(), out var result2))
			{
				return new ValueMetadata(result2);
			}
			return null;
		}
		return new ValueMetadata(input?.ToString());
	}

	private static string CastFieldIfRequired(string fieldSql, Type? type, IMethodWrapper wrapper)
	{
		if (wrapper == DefaultMethodWrapper.SqlServer && type == typeof(string))
		{
			return "CAST(" + fieldSql + " AS NVARCHAR(MAX))";
		}
		return fieldSql;
	}

	private static ExpressionType As(GetDataRequestFilterControls control)
	{
		return control switch
		{
			GetDataRequestFilterControls.MaxThen => ExpressionType.GreaterThan, 
			GetDataRequestFilterControls.MaxOrEqualsThen => ExpressionType.GreaterThanOrEqual, 
			GetDataRequestFilterControls.MinThen => ExpressionType.LessThan, 
			GetDataRequestFilterControls.MinOrEqualsThen => ExpressionType.LessThanOrEqual, 
			GetDataRequestFilterControls.Equals => ExpressionType.Equal, 
			GetDataRequestFilterControls.NotEquals => ExpressionType.NotEqual, 
			GetDataRequestFilterControls.Xor => ExpressionType.ExclusiveOr, 
			_ => ExpressionType.Default, 
		};
	}
}
