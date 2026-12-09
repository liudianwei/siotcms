using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Ao.Lang;
using CMS.Framework.Exceptions;
using CMS.Framework.Models.ObjectExtending;
using CMS.Unit.Authority.Services.Abstractions;
using Quartz.Util;

namespace CMS.Unit.Authority.Services;

public class DefaultUserExtendService : IUserExtendService
{
	private const char _splitChar = ';';

	private readonly IUserExtendConfig _userExtendConfig;

	private readonly ILanguageRoot _language;

	private Dictionary<string, List<CMSExtraPropertyDataSource>> _dataSourceCache = new Dictionary<string, List<CMSExtraPropertyDataSource>>();

	public DefaultUserExtendService(IUserExtendConfig userExtendConfig, ILanguageRoot languageRoot)
	{
		_userExtendConfig = userExtendConfig;
		_language = languageRoot;
	}

	public async Task ValidateAsync(CMSExtraPropertyValidationContext<Guid?> context)
	{
		foreach (CMSExtraPropertyConfig config in _userExtendConfig.GetExtraPropertyConfigs())
		{
			string value = config.GetValue(context.Item);
			if (config.IsRequired)
			{
				if (value.IsNullOrWhiteSpace())
				{
					throw new CMSArgumentException(_language["AuthorityManagement:ColumnCannotBeEmpty", new object[1] { config.Name }]);
				}
				if (config.DataType == ExtraColumnDataType.MultiSelectComboBox)
				{
					if (context.FromImport)
					{
						if (!value.Split(';').Any())
						{
							throw new CMSArgumentException(_language["AuthorityManagement:ColumnCannotBeEmpty", new object[1] { config.Name }]);
						}
					}
					else if (!config.GetValues(context.Item).Any())
					{
						throw new CMSArgumentException(_language["AuthorityManagement:ColumnCannotBeEmpty", new object[1] { config.Name }]);
					}
				}
			}
			if (value == null || value.IsNullOrWhiteSpace())
			{
				continue;
			}
			List<CMSExtraPropertyDataSource> value2 = new List<CMSExtraPropertyDataSource>();
			if ((config.DataType == ExtraColumnDataType.ComboBox || config.DataType == ExtraColumnDataType.MultiSelectComboBox) && !_dataSourceCache.TryGetValue(config.Code, out value2))
			{
				Dictionary<string, List<CMSExtraPropertyDataSource>> dataSourceCache = _dataSourceCache;
				string code = config.Code;
				List<CMSExtraPropertyDataSource> list = (dataSourceCache[code] = await _userExtendConfig.GetUserExtraPropertyDataSourceAsync(config.Code));
				value2 = list;
			}
			switch (config.DataType)
			{
			case ExtraColumnDataType.MultiSelectComboBox:
				if (context.FromImport)
				{
					List<string> list3 = new List<string>();
					string[] array = value.Split(';');
					foreach (string item in array)
					{
						CMSExtraPropertyDataSource cMSExtraPropertyDataSource2 = value2.Find((CMSExtraPropertyDataSource e) => e.Value == item);
						if (cMSExtraPropertyDataSource2 == null)
						{
							throw new CMSArgumentException(_language["AuthorityManagement:ColumnNotExist", new object[2] { config.Name, item }]);
						}
						list3.Add(cMSExtraPropertyDataSource2.Key);
					}
					config.SetValue(context.Item, list3.Distinct());
				}
				else if (!value2.Any((CMSExtraPropertyDataSource e) => config.GetValues(context.Item).Any((string f) => f == e.Key)))
				{
					throw new CMSArgumentException(_language["AuthorityManagement:ColumnNotExist", new object[2] { config.Name, value }]);
				}
				break;
			case ExtraColumnDataType.ComboBox:
				if (context.FromImport)
				{
					CMSExtraPropertyDataSource cMSExtraPropertyDataSource = value2.Find((CMSExtraPropertyDataSource e) => e.Value == value);
					if (cMSExtraPropertyDataSource == null)
					{
						throw new CMSArgumentException(_language["AuthorityManagement:ColumnNotExist", new object[2] { config.Name, value }]);
					}
					config.SetValue(context.Item, cMSExtraPropertyDataSource.Key);
				}
				else if (!value2.Any((CMSExtraPropertyDataSource e) => e.Key == value))
				{
					throw new CMSArgumentException(_language["AuthorityManagement:ColumnNotExist", new object[2] { config.Name, value }]);
				}
				break;
			case ExtraColumnDataType.DataTimePicker:
			{
				if (!DateTime.TryParseExact(value, config.DateTimeFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var result2) && !DateTime.TryParse(value, out result2))
				{
					throw new CMSArgumentException(_language["AuthorityManagement:ColumnNotAllow", new object[2] { config.Name, value }]);
				}
				break;
			}
			case ExtraColumnDataType.CheckBox:
				if (context.FromImport)
				{
					if (!new List<string>
					{
						_language["Yes", Array.Empty<object>()],
						_language["No", Array.Empty<object>()]
					}.Contains(value))
					{
						throw new CMSArgumentException(_language["AuthorityManagement:ColumnNotAllow", new object[2] { config.Name, value }]);
					}
					config.SetValue(context.Item, value == _language["Yes", Array.Empty<object>()]);
				}
				else
				{
					bool.TryParse(value, out var result);
					config.SetValue(context.Item, result);
				}
				break;
			}
		}
	}

	public async Task ProcessWhenQueryAsync(IEnumerable<IHasCMSExtraProperties> data)
	{
		foreach (IHasCMSExtraProperties item in data)
		{
			foreach (CMSExtraPropertyConfig config in _userExtendConfig.GetExtraPropertyConfigs())
			{
				string value = config.GetValue(item);
				if (value.IsNullOrWhiteSpace())
				{
					continue;
				}
				List<CMSExtraPropertyDataSource> ds = null;
				if ((config.DataType == ExtraColumnDataType.ComboBox || config.DataType == ExtraColumnDataType.MultiSelectComboBox) && !_dataSourceCache.TryGetValue(config.Code, out ds))
				{
					Dictionary<string, List<CMSExtraPropertyDataSource>> dataSourceCache = _dataSourceCache;
					string code = config.Code;
					List<CMSExtraPropertyDataSource> list = (dataSourceCache[code] = await _userExtendConfig.GetUserExtraPropertyDataSourceAsync(config.Code));
					ds = list;
				}
				string value2 = value;
				switch (config.DataType)
				{
				case ExtraColumnDataType.MultiSelectComboBox:
					value2 = string.Join(';', (from e in config.GetValues(item)
						select ds?.Find((CMSExtraPropertyDataSource f) => f.Key == e)?.Value into e
						where !e.IsNullOrWhiteSpace()
						select e).Distinct());
					break;
				case ExtraColumnDataType.ComboBox:
					value2 = ds?.Find((CMSExtraPropertyDataSource e) => e.Key == value)?.Value;
					break;
				case ExtraColumnDataType.DataTimePicker:
				{
					if (DateTime.TryParseExact(value, config.DateTimeFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var result2) || DateTime.TryParse(value, out result2))
					{
						value2 = result2.ToString(config.DateTimeFormat);
					}
					break;
				}
				case ExtraColumnDataType.CheckBox:
				{
					if (bool.TryParse(value, out var result))
					{
						value2 = (result ? _language["Yes", Array.Empty<object>()] : _language["No", Array.Empty<object>()]);
					}
					break;
				}
				}
				config.SetDisplayTxtValue(item, value2);
			}
		}
	}
}
