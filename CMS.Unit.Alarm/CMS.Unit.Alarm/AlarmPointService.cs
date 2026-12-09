using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CMS.Framework.Attributes;
using CMS.Framework.DataPipline;
using CMS.Project.Abstractions;
using CMS.Unit.Alarm.Abstractions;
using CMS.Unit.Alarm.Abstractions.Repository;
using CMS.Unit.Alarm.Abstractions.Services;
using CMS.Unit.Alarm.DTO;
using CMS.Unit.Alarm.Models;
using CMS.Unit.DataConfig.Abstractions;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using MiniExcelLibs;
using MiniExcelLibs.OpenXml;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;

namespace CMS.Unit.Alarm;

public class AlarmPointService : IAlarmPointService
{
	private readonly IAlarmPointRepository _repository;

	private readonly IAlarmPoint_AlarmTypeRepository _alarmPoint_AlarmTypeRepository;

	private readonly IAlarmTypeRepository _alarmTypeRepository;

	private readonly IAlarmTypeGroupRepository _alarmTypeGroupRepository;

	private readonly IAlarmGroupRepository _alarmGroupRepository;

	private readonly IAlarmLevelRepository _alarmLevelRepository;

	private readonly IFormulaValidator _formulaValidator;

	private readonly IProjectServiceRunner _runner;

	private readonly IAlarmDataOperator _alarmDataOperator;

	private readonly IAlarmConfigService _alarmConfigService;

	private readonly IAlarmMultipleLanguageService _alarmMultipleLanguageService;

	private readonly IAlarmPointProcessValueRepository _alarmPointProcessValueRepository;

	private readonly IAlarmProcessValueConfigRepository _alarmProcessValueConfigRepository;

	public AlarmPointService(IAlarmPointRepository repository, IAlarmPoint_AlarmTypeRepository alarmPoint_AlarmTypeRepository, IAlarmTypeRepository alarmTypeRepository, IAlarmTypeGroupRepository alarmTypeGroupRepository, IAlarmGroupRepository alarmGroupRepository, IAlarmLevelRepository alarmLevelRepository, IFormulaValidator formulaValidator, IProjectServiceRunner runner, IAlarmDataOperator alarmDataOperator, IAlarmConfigService alarmConfigService, IAlarmMultipleLanguageService alarmMultipleLanguageService, IAlarmPointProcessValueRepository alarmPointProcessValueRepository, IAlarmProcessValueConfigRepository alarmProcessValueConfigRepository)
	{
		_repository = repository ?? throw new ArgumentNullException("repository");
		_alarmPoint_AlarmTypeRepository = alarmPoint_AlarmTypeRepository ?? throw new ArgumentNullException("alarmPoint_AlarmTypeRepository");
		_alarmTypeRepository = alarmTypeRepository ?? throw new ArgumentNullException("alarmTypeRepository");
		_alarmTypeGroupRepository = alarmTypeGroupRepository ?? throw new ArgumentNullException("alarmTypeGroupRepository");
		_alarmGroupRepository = alarmGroupRepository ?? throw new ArgumentNullException("alarmGroupRepository");
		_alarmLevelRepository = alarmLevelRepository ?? throw new ArgumentNullException("alarmLevelRepository");
		_formulaValidator = formulaValidator ?? throw new ArgumentNullException("formulaValidator");
		_runner = runner ?? throw new ArgumentNullException("runner");
		_alarmDataOperator = alarmDataOperator ?? throw new ArgumentNullException("alarmDataOperator");
		_alarmConfigService = alarmConfigService ?? throw new ArgumentNullException("alarmConfigService");
		_alarmMultipleLanguageService = alarmMultipleLanguageService;
		_alarmPointProcessValueRepository = alarmPointProcessValueRepository;
		_alarmProcessValueConfigRepository = alarmProcessValueConfigRepository;
	}

	public AlarmPoint? Find(string alarmPointId)
	{
		AlarmPoint point = _repository.Find(Guid.Parse(alarmPointId));
		if (point == null)
		{
			return null;
		}
		point = point.ToJsonString().FromJsonString<AlarmPoint>();
		AlarmPoint_AlarmType mid = _alarmPoint_AlarmTypeRepository.AsQueryable().FirstOrDefault((AlarmPoint_AlarmType p) => p.AlarmPointID == point.Id);
		List<AlarmType> list = ((mid != null) ? (from p in _alarmTypeRepository.AsQueryable()
			where p.Id == mid.AlarmTypeID
			select p).ToList() : new List<AlarmType>());
		AlarmGroup alarmGroup = _alarmGroupRepository.Find(point.GroupID);
		AlarmLevel alarmLevel = _alarmLevelRepository.Find(point.LevelID);
		IEnumerable<AlarmTypeGroup> allAlarmTypeGroup = _alarmTypeGroupRepository.GetAll();
		list.ForEach((AlarmType x) =>
		{
			x.AlarmTypeGroup = allAlarmTypeGroup.First((AlarmTypeGroup t) => t.Id == x.GroupID);
		});
		point.AlarmGroup = alarmGroup;
		point.AlarmLevel = alarmLevel;
		point.AlarmTypes = list;
		return point;
	}

	public async Task<IEnumerable<AlarmPoint>> GetListAsync(List<Guid> alarmPointIds = null)
	{
		if (alarmPointIds == null || Enumerable.Count(alarmPointIds) == 0)
		{
			return await _repository.GetAllAsync();
		}
		return await EntityFrameworkQueryableExtensions.ToListAsync(from o in _repository.AsQueryable().AsNoTracking()
			where alarmPointIds.Contains(o.Id)
			select o);
	}

	public async Task<IEnumerable<AlarmPointDTO>> GetListAsync(Guid? alarmGroupID, Guid? alarmLevelID, Guid? alarmTypeID, string? keyword)
	{
		var source = from point in _repository.AsQueryable()
			join mid in _alarmPoint_AlarmTypeRepository.AsQueryable() on point.Id equals mid.AlarmPointID into midTemp
			from mid in midTemp.DefaultIfEmpty()
			join type in _alarmTypeRepository.AsQueryable() on mid.AlarmTypeID equals type.Id into typeTemp
			from type in typeTemp.DefaultIfEmpty()
			select new { point, type };
		if (alarmGroupID.HasValue)
		{
			source = source.Where(p => p.point.GroupID == alarmGroupID);
		}
		if (alarmLevelID.HasValue)
		{
			source = source.Where(p => p.point.LevelID == alarmLevelID);
		}
		if (alarmTypeID.HasValue)
		{
			source = source.Where(p => p.type.Id == alarmTypeID);
		}
		if (!string.IsNullOrEmpty(keyword))
		{
			source = source.Where(p => p.point.Name.Contains(keyword) || p.point.Content.Contains(keyword) || p.point.Expression.Contains(keyword) || p.point.Remark.Contains(keyword));
		}
		var group = from p in source.ToList()
			group p by p.point.Id;
		IEnumerable<AlarmGroup> allAlarmGroup = await _alarmGroupRepository.GetAllAsync();
		IEnumerable<AlarmLevel> allAlarmLevel = await _alarmLevelRepository.GetAllAsync();
		List<AlarmTypeGroup> allAlarmTypeGroup = (await _alarmTypeGroupRepository.GetAllAsync()).ToList();
		IEnumerable<AlarmPoint> result = group.Select(p =>
		{
			AlarmPoint temp = p.First().point;
			temp.AlarmGroup = allAlarmGroup.FirstOrDefault((AlarmGroup x) => x.Id == temp.GroupID);
			temp.AlarmLevel = allAlarmLevel.FirstOrDefault((AlarmLevel x) => x.Id == temp.LevelID);
			temp.AlarmTypes = (from x in p
				where x.type != null
				select x.type).ToList();
			return temp;
		});
		List<AlarmProcessValueConfig> processValueConfigs = await EntityFrameworkQueryableExtensions.ToListAsync(from a in _alarmProcessValueConfigRepository.AsQueryable()
			orderby a.SortOrder
			select a);
		List<Guid> alarmPointIds = result.Select((AlarmPoint p) => p.Id).ToList();
		List<AlarmPointProcessValue> alarmPointProcessValues = await EntityFrameworkQueryableExtensions.ToListAsync(from a in _alarmPointProcessValueRepository.AsQueryable()
			where alarmPointIds.Contains(a.AlarmPointId)
			select a);
		return (from p in result
			orderby p.CreateTime
			select Cast(p, allAlarmTypeGroup, processValueConfigs, alarmPointProcessValues)).ToList();
	}

	public async Task<IEnumerable<AlarmPoint>> GetListAsync()
	{
		var source = from point in _repository.AsQueryable()
			join mid in _alarmPoint_AlarmTypeRepository.AsQueryable() on point.Id equals mid.AlarmPointID into midTemp
			from mid in midTemp.DefaultIfEmpty()
			join type in _alarmTypeRepository.AsQueryable() on mid.AlarmTypeID equals type.Id into typeTemp
			from type in typeTemp.DefaultIfEmpty()
			select new { point, type };
		var group = from p in source.ToList()
			group p by p.point.Id;
		IEnumerable<AlarmGroup> allAlarmGroup = await _alarmGroupRepository.GetAllAsync();
		IEnumerable<AlarmLevel> allAlarmLevel = await _alarmLevelRepository.GetAllAsync();
		IEnumerable<AlarmTypeGroup> allAlarmTypeGroup = _alarmTypeGroupRepository.GetAll();
		List<AlarmProcessValueConfig> processValueConfigs = (await _alarmProcessValueConfigRepository.GetAllAsync()).ToList();
		List<AlarmPointProcessValue> processValues = (await _alarmPointProcessValueRepository.GetAllAsync()).ToList();
		return group.Select(p =>
		{
			AlarmPoint temp = p.First().point;
			temp.AlarmGroup = allAlarmGroup.FirstOrDefault((AlarmGroup x) => x.Id == temp.GroupID);
			temp.AlarmLevel = allAlarmLevel.FirstOrDefault((AlarmLevel x) => x.Id == temp.LevelID);
			temp.AlarmTypes = (from x in p
				where x.type != null
				select x.type).ToList();
			temp.AlarmTypes.ForEach((AlarmType alarmType) =>
			{
				alarmType.AlarmTypeGroup = allAlarmTypeGroup.FirstOrDefault((AlarmTypeGroup x) => x.Id == alarmType.GroupID);
			});
			InitializeAlarmPointProcessValues(temp, processValueConfigs, processValues);
			return temp;
		});
	}

	[Transactional]
	public async Task<List<AlarmPointDTO>> AddAsync(List<AlarmPointDTO> dtos)
	{
		List<AlarmPointDTO> result = new List<AlarmPointDTO>();
		if (dtos.Any((AlarmPointDTO p) => string.IsNullOrWhiteSpace(p.Name)))
		{
			throw new Exception("报警点名称为空");
		}
		if ((from p in dtos
			group p by p.Name).Any((IGrouping<string, AlarmPointDTO> p) => p.Count() > 1))
		{
			throw new Exception("传入的报警点名称存在重复项");
		}
		List<AlarmTypeGroup> allAlarmTypeGroup = (await _alarmTypeGroupRepository.GetAllAsync()).ToList();
		List<AlarmProcessValueConfig> processValueConfigs = await EntityFrameworkQueryableExtensions.ToListAsync(from a in _alarmProcessValueConfigRepository.AsQueryable()
			orderby a.SortOrder
			select a);
		foreach (AlarmPointDTO dto in dtos)
		{
			if (await _alarmGroupRepository.FindAsync(dto.GroupID) == null)
			{
				throw new Exception($"AlarmPoint Where GroupID={dto.GroupID} NotFound");
			}
			if (await _alarmLevelRepository.FindAsync(dto.LevelID) == null)
			{
				throw new Exception($"AlarmPoint Where LevelID={dto.LevelID} NotFound");
			}
			if (dto.TypeIDs.Any((Guid type) => _alarmTypeRepository.Find(type) == null))
			{
				throw new Exception("AlarmPoint.TypeIDs Contains Not Found Item");
			}
			if (await _repository.AsQueryable().FirstOrDefaultAsync((AlarmPoint p) => p.Name == dto.Name) != null)
			{
				throw new Exception("报警点名称存在重复项");
			}
			AlarmPoint entity = Cast(dto);
			entity = await _repository.AddAsync(entity);
			entity.MidAlarmTypes = dto.TypeIDs.Select((Guid x) => new AlarmPoint_AlarmType
			{
				Id = Guid.NewGuid(),
				AlarmPointID = dto.Id,
				AlarmTypeID = x
			}).ToList();
			await _alarmPoint_AlarmTypeRepository.AddRangeAsync(entity.MidAlarmTypes);
			List<AlarmPointProcessValue> processValues = castToAlarmPointProcessValues(dto.ProcessValues, processValueConfigs, entity.Id);
			await _alarmPointProcessValueRepository.AddRangeAsync(processValues);
			result.Add(Cast(entity, allAlarmTypeGroup, processValueConfigs, processValues));
		}
		await ReloadAlarmPipline();
		await _alarmMultipleLanguageService.SyncOriginalsAsync();
		return result;
	}

	[Transactional]
	public async Task<List<AlarmPointDTO>> UpdateAsync(List<AlarmPointDTO> dtos)
	{
		List<AlarmPointDTO> result = new List<AlarmPointDTO>();
		if (dtos.Any((AlarmPointDTO p) => string.IsNullOrWhiteSpace(p.Name)))
		{
			throw new Exception("报警点名称为空");
		}
		if ((from p in dtos
			group p by p.Name).Any((IGrouping<string, AlarmPointDTO> p) => p.Count() > 1))
		{
			throw new Exception("传入的报警点名称存在重复项");
		}
		List<AlarmTypeGroup> allAlarmTypeGroup = (await _alarmTypeGroupRepository.GetAllAsync()).ToList();
		List<AlarmProcessValueConfig> processValueConfigs = await EntityFrameworkQueryableExtensions.ToListAsync(from a in _alarmProcessValueConfigRepository.AsQueryable()
			orderby a.SortOrder
			select a);
		foreach (AlarmPointDTO dto in dtos)
		{
			AlarmPoint entity = await _repository.FindAsync(dto.Id);
			if (entity == null)
			{
				throw new Exception($"AlarmPoint.Id Where Id={dto.Id} NotFound");
			}
			if (await _alarmGroupRepository.FindAsync(dto.GroupID) == null)
			{
				throw new Exception($"AlarmPoint Where GroupID={dto.GroupID} NotFound");
			}
			if (await _alarmLevelRepository.FindAsync(dto.LevelID) == null)
			{
				throw new Exception($"AlarmPoint Where LevelID={dto.LevelID} NotFound");
			}
			if (dto.TypeIDs.Any((Guid type) => _alarmTypeRepository.Find(type) == null))
			{
				throw new Exception("AlarmPoint.TypeIDs Contains Not Found Item");
			}
			AlarmPoint existItme = _repository.AsQueryable().FirstOrDefault((AlarmPoint p) => p.Name == dto.Name);
			if (existItme != null && (existItme == null || (!dtos.Any((AlarmPointDTO p) => p.Id == existItme.Id && p.Name == existItme.Name) && !dtos.Any((AlarmPointDTO p) => p.Id != existItme.Id && p.Name != existItme.Name))))
			{
				throw new Exception("报警点名称存在重复项");
			}
			Cast(entity, dto);
			entity = await _repository.UpdateAsync(entity);
			_alarmDataOperator.SetAlarmTriggerState(dto.Id.ToString(), AlarmTriggerState.Inactive, out AlarmStateCacheItem _, isForceIgnoreToHistoryTable: true);
			(from p in _alarmPoint_AlarmTypeRepository.AsQueryable()
				where p.AlarmPointID == dto.Id
				select p).ToList().ForEach(_alarmPoint_AlarmTypeRepository.Delete);
			List<AlarmPoint_AlarmType> entities = dto.TypeIDs.Select((Guid x) => new AlarmPoint_AlarmType
			{
				Id = Guid.NewGuid(),
				AlarmPointID = dto.Id,
				AlarmTypeID = x
			}).ToList();
			await _alarmPoint_AlarmTypeRepository.AddRangeAsync(entities);
			List<AlarmPointProcessValue> entities2 = (from p in _alarmPointProcessValueRepository.AsQueryable()
				where p.AlarmPointId == dto.Id
				select p).ToList();
			await _alarmPointProcessValueRepository.DeleteRangeAsync(entities2);
			List<AlarmPointProcessValue> processValues = castToAlarmPointProcessValues(dto.ProcessValues, processValueConfigs, entity.Id);
			await _alarmPointProcessValueRepository.AddRangeAsync(processValues);
			result.Add(Cast(entity, allAlarmTypeGroup, processValueConfigs, processValues));
		}
		await ReloadAlarmPipline();
		await _alarmMultipleLanguageService.SyncOriginalsAsync();
		return result;
	}

	[Transactional]
	public async Task<bool> DeleteAsync(List<Guid> ids)
	{
		List<AlarmPoint> deleteAlarmPoints = new List<AlarmPoint>();
		foreach (Guid id in ids)
		{
			AlarmPoint alarmPoint = await _repository.FindAsync(id);
			if (alarmPoint == null)
			{
				throw new KeyNotFoundException($"AlarmPoint Where Id={id} NotFound");
			}
			deleteAlarmPoints.Add(alarmPoint);
		}
		List<AlarmPoint_AlarmType> entities = (from p in _alarmPoint_AlarmTypeRepository.AsQueryable()
			where ids.Contains(p.AlarmPointID)
			select p).ToList();
		await _alarmPoint_AlarmTypeRepository.DeleteRangeAsync(entities);
		List<AlarmPointProcessValue> entities2 = (from p in _alarmPointProcessValueRepository.AsQueryable()
			where ids.Contains(p.AlarmPointId)
			select p).ToList();
		await _alarmPointProcessValueRepository.DeleteRangeAsync(entities2);
		await _repository.DeleteRangeAsync(deleteAlarmPoints);
		deleteAlarmPoints.ForEach((AlarmPoint p) =>
		{
			_alarmDataOperator.SetAlarmTriggerState(p.Id.ToString(), AlarmTriggerState.Inactive, out AlarmStateCacheItem _, isForceIgnoreToHistoryTable: true);
		});
		await ReloadAlarmPipline();
		await _alarmMultipleLanguageService.SyncOriginalsAsync();
		return true;
	}

	public async Task<Stream> ExportAsync(Guid alarmGroupID, Guid? alarmLevelID, Guid? alarmTypeID, string? keyword)
	{
		List<Dictionary<byte, string>> datas = new List<Dictionary<byte, string>>();
		string value = "报警名称";
		string value2 = "报警信息";
		string value3 = "报警配置";
		string value4 = "报警级别";
		string value5 = "报警类别";
		string value6 = "持续时长";
		string value7 = "备注";
		Dictionary<byte, string> headRow = new Dictionary<byte, string>
		{
			{ 0, value },
			{ 1, value2 },
			{ 2, value3 },
			{ 3, value4 },
			{ 4, value5 },
			{ 5, value6 },
			{ 6, value7 }
		};
		List<AlarmProcessValueConfig> processValueConfigs = await EntityFrameworkQueryableExtensions.ToListAsync(from a in _alarmProcessValueConfigRepository.AsQueryable()
			orderby a.SortOrder
			select a);
		for (byte b = 0; b < processValueConfigs.Count; b++)
		{
			headRow[(byte)(b + 7)] = processValueConfigs[b].Name;
		}
		datas.Add(headRow);
		IEnumerable<AlarmPointDTO> enumerable = await GetListAsync(alarmGroupID, alarmLevelID, alarmTypeID, keyword);
		if (enumerable.Any())
		{
			foreach (AlarmPointDTO item in enumerable)
			{
				item.TypeNameJoin = string.Join('；', item.TypeNames);
				Dictionary<byte, string> dictionary = new Dictionary<byte, string>();
				dictionary[0] = item.Name;
				dictionary[1] = item.Content;
				dictionary[2] = item.Expression;
				dictionary[3] = item.LevelName;
				dictionary[4] = item.TypeNameJoin;
				dictionary[5] = item.Delay.ToString();
				dictionary[6] = item.Remark ?? string.Empty;
				for (byte b2 = 0; b2 < processValueConfigs.Count; b2++)
				{
					dictionary[(byte)(b2 + 7)] = item.ProcessValues[b2];
				}
				datas.Add(dictionary);
			}
		}
		MemoryStream memoryStream = new MemoryStream();
		memoryStream.SaveAs(datas, printHeader: false, "Sheet1", ExcelType.XLSX, new OpenXmlConfiguration
		{
			TableStyles = TableStyles.None,
			AutoFilter = false
		});
		memoryStream.Seek(0L, SeekOrigin.Begin);
		return memoryStream;
	}

	[Transactional]
	public async Task<Tuple<IEnumerable<Guid>, string>> ImportAsync(List<IFormFile> files, Guid alarmGroupID)
	{
		List<Guid> ids = new List<Guid>();
		string errorMessage = string.Empty;
		if (files == null || files.Count == 0)
		{
			errorMessage = "文件不能为空";
			return new Tuple<IEnumerable<Guid>, string>(ids, errorMessage);
		}
		if (_alarmGroupRepository.Find(alarmGroupID) == null)
		{
			errorMessage = $"不存在ID为 {alarmGroupID} 的报警组";
			return new Tuple<IEnumerable<Guid>, string>(ids, errorMessage);
		}
		List<AlarmLevel> allLevels = _alarmLevelRepository.AsQueryable().ToList();
		List<AlarmType> allTypes = _alarmTypeRepository.AsQueryable().ToList();
		List<AlarmTypeGroup> allTypeGroups = _alarmTypeGroupRepository.AsQueryable().ToList();
		List<AlarmProcessValueConfig> processValueConfigs = await EntityFrameworkQueryableExtensions.ToListAsync(from a in _alarmProcessValueConfigRepository.AsQueryable()
			orderby a.SortOrder
			select a);
		IFormFile formFile = files[0];
		using Stream stream = formFile.OpenReadStream();
		List<AlarmPointDTO> excelDtos = GetExcelDtos(stream, processValueConfigs);
		if (excelDtos.Count == 0)
		{
			errorMessage = "数据行数为零";
			return new Tuple<IEnumerable<Guid>, string>(ids, errorMessage);
		}
		if (excelDtos.Any((AlarmPointDTO p) => string.IsNullOrEmpty(p.Name)))
		{
			errorMessage = "报警名称 存在空值";
			return new Tuple<IEnumerable<Guid>, string>(ids, errorMessage);
		}
		if ((from p in excelDtos
			group p by p.Name).Any((IGrouping<string, AlarmPointDTO> p) => p.Count() > 1))
		{
			errorMessage = "报警名称 存在重名";
			return new Tuple<IEnumerable<Guid>, string>(ids, errorMessage);
		}
		if (excelDtos.Any((AlarmPointDTO p) => string.IsNullOrEmpty(p.Content)))
		{
			errorMessage = "报警信息 存在空值";
			return new Tuple<IEnumerable<Guid>, string>(ids, errorMessage);
		}
		if (excelDtos.Any((AlarmPointDTO p) => string.IsNullOrEmpty(p.Expression)))
		{
			errorMessage = "报警配置 存在空值";
			return new Tuple<IEnumerable<Guid>, string>(ids, errorMessage);
		}
		if (excelDtos.Any((AlarmPointDTO p) => string.IsNullOrEmpty(p.LevelName)))
		{
			errorMessage = "报警级别 存在空值";
			return new Tuple<IEnumerable<Guid>, string>(ids, errorMessage);
		}
		IEnumerable<AlarmPoint> all = _repository.GetAll();
		List<AlarmPoint> list = new List<AlarmPoint>();
		List<AlarmPoint> updateAlarmPoints = new List<AlarmPoint>();
		List<AlarmPoint_AlarmType> addAlarmPoint_AlarmTypes = new List<AlarmPoint_AlarmType>();
		List<AlarmPoint_AlarmType> deleteAlarmPoint_AlarmTypes = new List<AlarmPoint_AlarmType>();
		List<AlarmPointProcessValue> addAlarmPointProcessValues = new List<AlarmPointProcessValue>();
		List<AlarmPointProcessValue> deleteAlarmPointProcessValues = new List<AlarmPointProcessValue>();
		DateTime dateTime = DateTime.Now;
		int num = 1;
		foreach (AlarmPointDTO line in excelDtos)
		{
			List<AlarmType> list2 = new List<AlarmType>();
			num++;
			AlarmLevel alarmLevel = allLevels.FirstOrDefault((AlarmLevel p) => p.Name == line.LevelName);
			if (alarmLevel == null)
			{
				errorMessage = $"第{num}行 报警级别 {line.LevelName} 不存在";
				return new Tuple<IEnumerable<Guid>, string>(ids, errorMessage);
			}
			if (!string.IsNullOrEmpty(line.TypeNameJoin))
			{
				string[] array = line.TypeNameJoin.Replace(';', '；').Replace(':', '：').Split('；');
				foreach (string text in array)
				{
					if (!text.Contains('：'))
					{
						errorMessage = $"第{num}行 报警类别 {text} 缺少类别组";
						return new Tuple<IEnumerable<Guid>, string>(ids, errorMessage);
					}
					string[] groupAndType = text.Split('：');
					AlarmTypeGroup typeGroup = allTypeGroups.FirstOrDefault((AlarmTypeGroup p) => p.Name == groupAndType[0]);
					if (typeGroup == null)
					{
						errorMessage = $"第{num}行 报警类别组 {groupAndType[0]} 不存在";
						return new Tuple<IEnumerable<Guid>, string>(ids, errorMessage);
					}
					AlarmType alarmType = allTypes.FirstOrDefault((AlarmType p) => p.Name == groupAndType[1] && p.GroupID == typeGroup.Id);
					if (alarmType == null)
					{
						errorMessage = $"第{num}行 报警类别 {groupAndType[1]} 不存在";
						return new Tuple<IEnumerable<Guid>, string>(ids, errorMessage);
					}
					list2.Add(alarmType);
				}
			}
			(bool, string) tuple = _formulaValidator.Validate(line.Expression);
			if (!tuple.Item1)
			{
				errorMessage = $"第{num}行 报警配置 {tuple.Item2}";
				return new Tuple<IEnumerable<Guid>, string>(ids, errorMessage);
			}
			AlarmPoint entity = all.FirstOrDefault((AlarmPoint p) => p.Name == line.Name);
			if (entity == null)
			{
				entity = Cast(line);
				entity.Id = Guid.NewGuid();
				entity.GroupID = alarmGroupID;
				entity.LevelID = alarmLevel.Id;
				entity.CreateTime = DateTime.Now;
				if (entity.CreateTime <= dateTime)
				{
					entity.CreateTime = dateTime.AddMilliseconds(1.0);
				}
				dateTime = entity.CreateTime;
				list.Add(entity);
				List<AlarmPoint_AlarmType> collection = list2.Select((AlarmType x) => new AlarmPoint_AlarmType
				{
					Id = Guid.NewGuid(),
					AlarmPointID = entity.Id,
					AlarmTypeID = x.Id
				}).ToList();
				addAlarmPoint_AlarmTypes.AddRange(collection);
				List<AlarmPointProcessValue> collection2 = castToAlarmPointProcessValues(line.ProcessValues, processValueConfigs, entity.Id);
				addAlarmPointProcessValues.AddRange(collection2);
			}
			else
			{
				if (alarmGroupID != entity.GroupID)
				{
					errorMessage = $"第{num}行 报警点名称 {line.Name} 已存在于其他报警组";
					return new Tuple<IEnumerable<Guid>, string>(ids, errorMessage);
				}
				entity.Content = line.Content;
				entity.Expression = line.Expression;
				entity.LevelID = alarmLevel.Id;
				entity.Delay = line.Delay;
				entity.Remark = line.Remark;
				updateAlarmPoints.Add(entity);
				List<AlarmPoint_AlarmType> collection3 = (from p in _alarmPoint_AlarmTypeRepository.AsQueryable()
					where p.AlarmPointID == entity.Id
					select p).ToList();
				deleteAlarmPoint_AlarmTypes.AddRange(collection3);
				List<AlarmPoint_AlarmType> collection4 = list2.Select((AlarmType x) => new AlarmPoint_AlarmType
				{
					Id = Guid.NewGuid(),
					AlarmPointID = entity.Id,
					AlarmTypeID = x.Id
				}).ToList();
				addAlarmPoint_AlarmTypes.AddRange(collection4);
				List<AlarmPointProcessValue> collection5 = (from p in _alarmPointProcessValueRepository.AsQueryable()
					where p.AlarmPointId == entity.Id
					select p).ToList();
				deleteAlarmPointProcessValues.AddRange(collection5);
				List<AlarmPointProcessValue> collection6 = castToAlarmPointProcessValues(line.ProcessValues, processValueConfigs, entity.Id);
				addAlarmPointProcessValues.AddRange(collection6);
			}
			ids.Add(entity.Id);
		}
		await _repository.AddRangeAsync(list);
		await _repository.UpdateRangeAsync(updateAlarmPoints);
		await _alarmPoint_AlarmTypeRepository.DeleteRangeAsync(deleteAlarmPoint_AlarmTypes);
		await _alarmPoint_AlarmTypeRepository.AddRangeAsync(addAlarmPoint_AlarmTypes);
		await _alarmPointProcessValueRepository.DeleteRangeAsync(deleteAlarmPointProcessValues);
		await _alarmPointProcessValueRepository.AddRangeAsync(addAlarmPointProcessValues);
		if (string.IsNullOrEmpty(errorMessage))
		{
			await ReloadAlarmPipline();
		}
		await _alarmMultipleLanguageService.SyncOriginalsAsync();
		return new Tuple<IEnumerable<Guid>, string>(ids, errorMessage);
	}

	public async Task<List<AlarmPointDTO>> CheckLinkRealtimeRecordAsync(List<Guid> ids)
	{
		List<AlarmPointDTO> result = new List<AlarmPointDTO>();
		IEnumerable<AlarmPoint> allAlarmPoint = await _repository.GetAllAsync();
		List<AlarmTypeGroup> allAlarmTypeGroup = (await _alarmTypeGroupRepository.GetAllAsync()).ToList();
		List<AlarmProcessValueConfig> processValueConfigs = await EntityFrameworkQueryableExtensions.ToListAsync(from a in _alarmProcessValueConfigRepository.AsQueryable()
			orderby a.SortOrder
			select a);
		List<AlarmPointProcessValue> alarmPointProcessValues = await EntityFrameworkQueryableExtensions.ToListAsync(from a in _alarmPointProcessValueRepository.AsQueryable()
			where ids.Contains(a.AlarmPointId)
			select a);
		ids.ForEach((Guid id) =>
		{
			if (_alarmDataOperator.GetAlarmTriggerState(id.ToString()) == AlarmTriggerState.Active)
			{
				AlarmPoint alarmPoint = allAlarmPoint.FirstOrDefault((AlarmPoint p) => p.Id == id);
				if (alarmPoint != null)
				{
					result.Add(Cast(alarmPoint, allAlarmTypeGroup, processValueConfigs, alarmPointProcessValues));
				}
			}
		});
		return result;
	}

	private AlarmPointDTO Cast(AlarmPoint input, List<AlarmTypeGroup> allTypeGroups, List<AlarmProcessValueConfig> processValueConfigs, List<AlarmPointProcessValue> alarmPointProcessValues)
	{
		AlarmPointDTO alarmPointDTO = new AlarmPointDTO
		{
			Id = input.Id,
			GroupID = input.GroupID,
			GroupName = input.AlarmGroup?.Name,
			Name = input.Name,
			Content = input.Content,
			Expression = input.Expression,
			LevelID = input.LevelID,
			LevelName = input.AlarmLevel?.Name,
			Delay = input.Delay,
			Remark = input.Remark,
			TypeIDs = input.AlarmTypes.Select((AlarmType p) => p.Id).ToList(),
			TypeNames = input.AlarmTypes.Select((AlarmType p) => CastAlarmTypeDisplayName(p, allTypeGroups)).ToList(),
			TypeNameJoin = string.Join('；', input.AlarmTypes.Select((AlarmType p) => p.Name))
		};
		foreach (AlarmProcessValueConfig processValueConfig in processValueConfigs)
		{
			AlarmPointProcessValue alarmPointProcessValue = alarmPointProcessValues.FirstOrDefault((AlarmPointProcessValue a) => a.AlarmPointId == input.Id && a.ConfigId == processValueConfig.Id);
			alarmPointDTO.ProcessValues.Add((alarmPointProcessValue == null) ? string.Empty : alarmPointProcessValue.Expression);
		}
		return alarmPointDTO;
	}

	private string CastAlarmTypeDisplayName(AlarmType type, List<AlarmTypeGroup> allTypeGroups)
	{
		AlarmTypeGroup alarmTypeGroup = allTypeGroups.FirstOrDefault((AlarmTypeGroup p) => p.Id == type.GroupID);
		if (alarmTypeGroup != null)
		{
			return $"{alarmTypeGroup.Name}{'：'}{type.Name}";
		}
		return type.Name;
	}

	private AlarmPoint Cast(AlarmPointDTO dto)
	{
		return new AlarmPoint
		{
			Id = dto.Id,
			GroupID = dto.GroupID,
			Name = dto.Name,
			Content = dto.Content,
			Expression = dto.Expression,
			LevelID = dto.LevelID,
			Delay = dto.Delay,
			Remark = dto.Remark
		};
	}

	private void Cast(AlarmPoint entity, AlarmPointDTO dto)
	{
		entity.Id = dto.Id;
		entity.GroupID = dto.GroupID;
		entity.Name = dto.Name;
		entity.Content = dto.Content;
		entity.Expression = dto.Expression;
		entity.LevelID = dto.LevelID;
		entity.Delay = dto.Delay;
		entity.Remark = dto.Remark;
	}

	private List<AlarmPointProcessValue> castToAlarmPointProcessValues(List<string> processValues, List<AlarmProcessValueConfig> processValueConfigs, Guid alarmPointId)
	{
		List<AlarmPointProcessValue> list = new List<AlarmPointProcessValue>();
		int num = 0;
		foreach (AlarmProcessValueConfig processValueConfig in processValueConfigs)
		{
			if (processValues.Count <= num)
			{
				break;
			}
			string text = processValues[num];
			if (!string.IsNullOrWhiteSpace(text))
			{
				AlarmPointProcessValue item = new AlarmPointProcessValue
				{
					Id = Guid.NewGuid(),
					AlarmPointId = alarmPointId,
					ConfigId = processValueConfig.Id,
					Expression = text
				};
				list.Add(item);
			}
			num++;
		}
		return list;
	}

	private void InitializeAlarmPointProcessValues(AlarmPoint entity, List<AlarmProcessValueConfig> processValueConfigs, List<AlarmPointProcessValue> processValues)
	{
		foreach (AlarmPointProcessValue processValue in processValues.Where((AlarmPointProcessValue a) => a.AlarmPointId == entity.Id).ToList())
		{
			AlarmProcessValueConfig alarmProcessValueConfig = processValueConfigs.FirstOrDefault((AlarmProcessValueConfig a) => a.Id == processValue.ConfigId);
			if (alarmProcessValueConfig != null)
			{
				entity.ProcessValueConfigs.Add(new AlarmPointProcessValueConfig
				{
					Name = alarmProcessValueConfig.Name,
					DataType = alarmProcessValueConfig.DataType,
					Expression = processValue.Expression
				});
			}
		}
	}

	private async Task ReloadAlarmPipline()
	{
		Thread.Sleep(TimeSpan.FromSeconds((await _alarmConfigService.GetConfigAsync()).Frequency));
		await _runner.ReloadServiceAsync("alarm");
	}

	private List<AlarmPointDTO> GetExcelDtos(Stream stream, List<AlarmProcessValueConfig> processValueConfigs)
	{
		ISheet sheetAt = new XSSFWorkbook(stream).GetSheetAt(0);
		List<string> headerNames = GetHeaderNames(sheetAt);
		List<AlarmPointDTO> list = new List<AlarmPointDTO>();
		for (int i = 1; i < sheetAt.LastRowNum + 1; i++)
		{
			AlarmPointDTO alarmPointDTO = new AlarmPointDTO();
			list.Add(alarmPointDTO);
			IRow row = sheetAt.GetRow(i);
			alarmPointDTO.Name = row.GetCell(0)?.ToString() ?? string.Empty;
			alarmPointDTO.Content = row.GetCell(1)?.ToString() ?? string.Empty;
			alarmPointDTO.Expression = row.GetCell(2)?.ToString() ?? string.Empty;
			alarmPointDTO.LevelName = row.GetCell(3)?.ToString() ?? string.Empty;
			alarmPointDTO.TypeNameJoin = row.GetCell(4)?.ToString() ?? string.Empty;
			alarmPointDTO.Remark = row.GetCell(6)?.ToString() ?? string.Empty;
			string s = row.GetCell(5)?.ToString() ?? string.Empty;
			alarmPointDTO.Delay = (int.TryParse(s, out var result) ? result : 0);
			foreach (AlarmProcessValueConfig processValueConfig in processValueConfigs)
			{
				int columnIndex = GetColumnIndex(headerNames, processValueConfig.Name);
				if (columnIndex > 0)
				{
					string text = row.GetCell(columnIndex)?.ToString();
					alarmPointDTO.ProcessValues.Add(text ?? string.Empty);
				}
				else
				{
					alarmPointDTO.ProcessValues.Add(string.Empty);
				}
			}
		}
		return list;
	}

	private List<string> GetHeaderNames(ISheet sheet)
	{
		IRow row = sheet.GetRow(0);
		List<string> list = new List<string>();
		for (int i = 0; i < row.LastCellNum; i++)
		{
			string text = row.GetCell(i)?.StringCellValue;
			if (!string.IsNullOrWhiteSpace(text))
			{
				list.Add(text);
			}
		}
		return list;
	}

	private int GetColumnIndex(List<string> headers, string name)
	{
		try
		{
			return headers.FindIndex((string a) => a == name);
		}
		catch (Exception)
		{
			return 0;
		}
	}
}
