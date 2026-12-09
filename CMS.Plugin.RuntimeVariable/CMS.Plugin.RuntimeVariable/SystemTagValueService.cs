using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CMS.Framework.Variable;
using CMS.Framework.Variable.VariableConfig;
using CMS.Unit.Base.Core.Models;
using CMS.Unit.RuntimeValue.Abstractions;
using CMS.Unit.RuntimeValue.Models;
using Microsoft.Extensions.Logging;

namespace CMS.Plugin.RuntimeVariable;

public class SystemTagValueService
{
	private readonly IVariableTypeDeterminer _typeDeterminer;

	private readonly ClientInfoService _clientInfoService;

	private ShiftSection[] _shiftSections;

	private Timer? _timer;

	private string? _lastShift;

	private DateTime? _lastShiftDate;

	private readonly ILogger _logger;

	private Dictionary<string, DateTime> _timeCache = new Dictionary<string, DateTime>();

	public SystemTagValueService(IVariableTypeDeterminer typeDeterminer, ClientInfoService clientInfoService, ILogger<SystemTagValueService> logger)
	{
		_logger = logger ?? throw new ArgumentNullException("logger");
		_typeDeterminer = typeDeterminer;
		_clientInfoService = clientInfoService;
		_shiftSections = Array.Empty<ShiftSection>();
	}

	public Task LoadAsync(Shift[] shifts)
	{
		UpdateClientValue();
		_clientInfoService.ClientChanged += OnClientChanged;
		if (_timer != null)
		{
			_timer.Dispose();
		}
		_shiftSections = ShiftSection.FromShifts(shifts);
		_timer = new Timer((object? obj) =>
		{
			try
			{
				UpdateServerValue();
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, ex.Message);
			}
		}, null, TimeSpan.Zero, TimeSpan.FromMilliseconds(100.0));
		return Task.CompletedTask;
	}

	public Task UnloadAsync()
	{
		if (_timer != null)
		{
			_lastShift = null;
			_lastShiftDate = null;
			_timer.Dispose();
		}
		_timeCache.Clear();
		_clientInfoService.ClientChanged -= OnClientChanged;
		return Task.CompletedTask;
	}

	private void UpdateServerValue()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		DateTime nowTime = DateTime.Now;
		DateTime dateTime = new DateTime(nowTime.Year, nowTime.Month, nowTime.Day, nowTime.Hour, nowTime.Minute, nowTime.Second);
		string key = "System_Date";
		DateTime date = dateTime.Date;
		if (!_timeCache.ContainsKey(key) || date > _timeCache[key])
		{
			dictionary.Add(key, date);
			_timeCache[key] = date;
		}
		string key2 = "System_Time";
		string key3 = "System_DateTime";
		if (!_timeCache.ContainsKey(key2) || dateTime > _timeCache[key2])
		{
			dictionary.Add(key2, dateTime);
			dictionary.Add(key3, dateTime);
			_timeCache[key2] = dateTime;
		}
		if (_shiftSections.Length != 0)
		{
			string text = _shiftSections.FirstOrDefault((ShiftSection p) => TimeOnly.FromDateTime(nowTime) >= p.Start && TimeOnly.FromDateTime(nowTime) < p.End)?.Name ?? string.Empty;
			if (text != _lastShift)
			{
				_lastShift = text;
				dictionary.Add("System_Shift", text);
			}
			DateTime dateTime2 = ((TimeOnly.FromDateTime(nowTime) >= _shiftSections.First().Start) ? nowTime.Date : nowTime.AddDays(-1.0).Date);
			DateTime value = dateTime2;
			DateTime? lastShiftDate = _lastShiftDate;
			if (value != lastShiftDate)
			{
				_lastShiftDate = dateTime2;
				dictionary.Add("System_ShiftDate", dateTime2);
			}
		}
		if (dictionary.Count > 0)
		{
			RaiseTagChanged(_typeDeterminer.CachePool.Default, dictionary);
		}
	}

	private void UpdateClientValue()
	{
		ClientInfo[] allClientInfo = _clientInfoService.GetAllClientInfo();
		foreach (ClientInfo clientInfo in allClientInfo)
		{
			Dictionary<string, object> clientTagValues = GetClientTagValues(clientInfo);
			IVariableDataCache dataCache = _typeDeterminer.CachePool.GetDataCache(clientInfo.Id);
			RaiseTagChanged(dataCache, clientTagValues);
		}
	}

	private void OnClientChanged(object? sender, ClientChangedEventArgs e)
	{
		Dictionary<string, object> clientTagValues = GetClientTagValues(e.Info);
		IVariableDataCache dataCache = _typeDeterminer.CachePool.GetDataCache(e.Info.Id);
		RaiseTagChanged(dataCache, clientTagValues);
	}

	private void RaiseTagChanged(IVariableDataCache dataCache, Dictionary<string, object?> keyValues)
	{
		IVariableAdapter systemAdapter = _typeDeterminer.GetAdapterByName("system");
		if (systemAdapter != null)
		{
			List<TagValueChanged> source = keyValues.Select((KeyValuePair<string, object> x) => new TagValueChanged(x.Key, null, GetVariableValue(systemAdapter.GetTag(x.Key), x.Value))).ToList();
			dataCache.WriteAndNotify(source.ToDictionary((TagValueChanged x) => x.Name, (TagValueChanged x) => x.New), systemAdapter, DateTime.Now);
		}
	}

	private Dictionary<string, object?> GetClientTagValues(ClientInfo clientInfo)
	{
		return new Dictionary<string, object>
		{
			{ "Client_IP", clientInfo.IP },
			{ "Client_Type", clientInfo.Type },
			{ "Client_LoginUser", clientInfo.LoginUser },
			{ "Client_LoginUserName", clientInfo.LoginUserName },
			{ "Client_LoginUserRole", clientInfo.LoginUserRole },
			{ "Client_LoginUserPhoneNumber", clientInfo.LoginUserPhoneNumber },
			{ "Client_LoginUserEmail", clientInfo.LoginUserEmail },
			{ "Client_LoginUserCardNumber", clientInfo.LoginUserCardNumber }
		};
	}

	private IVariableValue GetVariableValue(VariableInfo? variableInfo, object? value)
	{
		return new VariableValue
		{
			Value = value,
			DataQuality = DataQuality.Good,
			UpdateTime = DateTime.Now,
			Tag = variableInfo,
			Mode = ReadWriteMode.Read
		};
	}
}
