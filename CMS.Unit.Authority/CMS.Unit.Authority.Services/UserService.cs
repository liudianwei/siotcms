using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Ao.Lang;
using Autofac.Extras.DynamicProxy;
using CMS.ConfigDb;
using CMS.Framework.AOP.Interceptors;
using CMS.Framework.Attributes;
using CMS.Framework.Exceptions;
using CMS.Framework.Login;
using CMS.Framework.Models.ObjectExtending;
using CMS.RuntimeDb.Models.Entities;
using CMS.RuntimeDb.Models.Enums;
using CMS.RuntimeDb.UnitOfWork;
using CMS.Unit.Authority.Models;
using CMS.Unit.Authority.Models.Enums;
using CMS.Unit.Authority.Repository.Abstracstions;
using CMS.Unit.Authority.Services.Abstractions;
using CMS.Unit.Authority.Utility;
using CMS.Unit.Log.Models;
using CMS.Unit.View.Models.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MiniExcelLibs;
using MiniExcelLibs.OpenXml;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using Quartz.Util;
using SecurityLogin;

namespace CMS.Unit.Authority.Services;

[Intercept(typeof(TransactionInterceptor<RuntimeDbUnitOfWork>))]
public class UserService : IUserService
{
	private static readonly JsonSerializerSettings SettingSerializerOptions = new JsonSerializerSettings
	{
		ContractResolver = new CamelCasePropertyNamesContractResolver()
	};

	private readonly IUserRepository _userRepository;

	private readonly IRoleRepository _roleRepository;

	private readonly IOrganizationRepository _organizationRepository;

	private readonly IUserRoleRepository _userRoleRepository;

	private readonly IPasswordHistoryRepository _passwordHistoryRepository;

	private readonly UserLoginService<CMSUser> _userLoginService;

	private readonly UserManager<CMSUser> _userManager;

	private readonly ILanguageRoot _language;

	private readonly ConfigDbContext _configDbContext;

	private readonly string _userName;

	private readonly IServiceProvider _serviceProvider;

	private IUserExtendService? _userExtendService => _serviceProvider.GetService<IUserExtendService>();

	private IUserExtendConfig? _userExtendConfig => _serviceProvider.GetService<IUserExtendConfig>();

	public UserService(IUserRepository userRepository, IRoleRepository roleRepository, IOrganizationRepository organizationRepository, IUserRoleRepository userRoleRepository, IPasswordHistoryRepository passwordHistoryRepository, UserLoginService<CMSUser> userLoginService, UserManager<CMSUser> userManager, ILanguageRoot language, IHttpContextAccessor httpContextAccessor, ConfigDbContext configDbContext, IServiceProvider serviceProvider)
	{
		_userRepository = userRepository;
		_roleRepository = roleRepository;
		_organizationRepository = organizationRepository;
		_userRoleRepository = userRoleRepository;
		_passwordHistoryRepository = passwordHistoryRepository;
		_userLoginService = userLoginService;
		_userManager = userManager;
		_language = language;
		_configDbContext = configDbContext;
		_serviceProvider = serviceProvider;
		_userName = httpContextAccessor.HttpContext?.User.Claims.FirstOrDefault((Claim l) => l.Type == "http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name")?.Value ?? string.Empty;
	}

	public async Task<IEnumerable<UserGetDTO>> GetAllUsers()
	{
		List<CMSUser> users = (from l in await _userRepository.GetAllAsync()
			where l.UserName != "Tourist"
			orderby l.Sort
			select l).ToList();
		return await ToDtoList(users);
	}

	public async Task<IEnumerable<UserGetDTO>> GetUsers(Guid? orgId, string? keyword)
	{
		IQueryable<CMSUser> queryable = from l in _userRepository.AsQueryable()
			where l.UserName != "Tourist"
			select l;
		if (orgId.HasValue && orgId.Value != Guid.Empty)
		{
			IEnumerable<Guid> childOrgIds = from l in OrganizationTool.FindChildOrganizations(organizations: await _organizationRepository.GetAllAsync(), parent: await _organizationRepository.Validate(_language, orgId.Value))
				select l.Id;
			queryable = queryable.Where((CMSUser l) => childOrgIds.Contains(l.OrganizationId));
		}
		if (!string.IsNullOrWhiteSpace(keyword))
		{
			queryable = queryable.Where((CMSUser l) => l.UserName.Contains(keyword) || l.Name.Contains(keyword));
		}
		return await ToDtoList(await EntityFrameworkQueryableExtensions.ToListAsync(queryable));
	}

	public async Task<UserGetDTO?> GetUser(Guid id)
	{
		CMSUser user = await _userRepository.FindAsync(id);
		if (user != null)
		{
			IEnumerable<CMSRole> roles = await _roleRepository.GetAllAsync();
			IEnumerable<Organization> organizations = await _organizationRepository.GetAllAsync();
			IEnumerable<CMSUserRole> userRoles = await _userRoleRepository.GetAllAsync();
			UserGetDTO dto = new UserGetDTO
			{
				Id = user.Id,
				UserName = user.UserName,
				Name = user.Name,
				ExtraProperties = user.ExtraProperties,
				PhoneNumber = user.PhoneNumber,
				Email = user.Email,
				CardNumber = user.CardNumber
			};
			SetUserRoles(dto, user, roles, userRoles);
			SetUserOrganization(dto, user, organizations);
			if (_userExtendService != null)
			{
				await _userExtendService.ProcessWhenQueryAsync(new List<IHasCMSExtraProperties> { dto });
			}
			return dto;
		}
		return null;
	}

	[Transactional]
	public async Task<(Guid, ModuleLogAddDTO)> AddUser(UserAddDTO user)
	{
		if (user.RoleIds == null)
		{
			user.RoleIds = new List<Guid>();
		}
		Guid organizationId = user.OrganizationId ?? Guid.Empty;
		await _userRepository.ValidateUserName(_language, user.UserName, Guid.Empty);
		user.UserName = user.UserName.Replace(" ", string.Empty);
		ValidateIdentityEmpty(user.Identity);
		string password = await ValidatePassword(user.Password, user.Identity);
		await ValidatePlainPassword(password);
		user.Password = password;
		ValidateNameEmpty(user.Name);
		user.Name = user.Name.Replace(" ", string.Empty);
		if (user.RoleIds.Count > 0)
		{
			user.RoleIds = user.RoleIds.Where((Guid l) => l != Guid.Empty).Distinct().ToList();
			await _roleRepository.ValidateIds(_language, user.RoleIds, null);
		}
		await _organizationRepository.ValidateId(_language, organizationId);
		if (_userExtendService != null)
		{
			await _userExtendService.ValidateAsync(new CMSExtraPropertyValidationContext<Guid?>(user));
		}
		await _userRepository.GetMaxSortAsync();
		UserWithId addUser = new UserWithId(user)
		{
			Id = Guid.NewGuid()
		};
		DateTime now = DateTime.Now;
		await ExcuteAddUsers(new List<UserWithId> { addUser }, now);
		ModuleLogAddDTO item = new ModuleLogAddDTO
		{
			RecordTime = now,
			UserName = _userName,
			ModuleKey = "ModuleKey:userManagement",
			Target = user.UserName,
			Type = LogType.Add,
			DynamicParamList = new List<ModuleLogDynamicParam>
			{
				new ModuleLogDynamicParam
				{
					Key = "LogManagement:AddUser"
				}
			}
		};
		return (addUser.Id, item);
	}

	[Transactional]
	public async Task<ModuleLogAddDTO?> UpdateUser(Guid id, UserUpdateDTO user)
	{
		Guid organizationId = user.OrganizationId ?? Guid.Empty;
		if (user.RoleIds == null)
		{
			user.RoleIds = new List<Guid>();
		}
		CMSUser oldUser = await _userRepository.ValidateId(_language, id);
		await _userRepository.ValidateUserName(_language, user.UserName, id);
		user.UserName = user.UserName.Replace(" ", string.Empty);
		ValidateNameEmpty(user.Name);
		user.Name = user.Name.Replace(" ", string.Empty);
		IOrderedEnumerable<CMSRole> roles = (await _roleRepository.GetAllAsync()).OrderBy((CMSRole l) => l.Sort);
		if (user.RoleIds.Count > 0)
		{
			user.RoleIds = user.RoleIds.Where((Guid l) => l != Guid.Empty).Distinct().ToList();
			await _roleRepository.ValidateIds(_language, user.RoleIds, roles.ToDictionary((CMSRole l) => l.Id));
		}
		IEnumerable<CMSUserRole> enumerable = await _userRoleRepository.GetByUserIdAsync(id);
		string[] oldRoleNames = ((enumerable.Count() <= 0) ? new string[0] : (from ur in enumerable
			join r in roles on ur.RoleId equals r.Id
			orderby r.Sort
			select r.Name).Distinct().ToArray());
		string[] newRoleNames = (from ur in user.RoleIds
			join r in roles on ur equals r.Id
			orderby r.Sort
			select r.Name).Distinct().ToArray();
		IEnumerable<Organization> organizations = await _organizationRepository.GetAllAsync();
		string oldOrgName = string.Empty;
		if (oldUser.OrganizationId != Guid.Empty)
		{
			oldOrgName = OrganizationTool.GetOrganizationFullName(oldUser.OrganizationId, organizations);
		}
		string newOrgName = string.Empty;
		if (organizationId != Guid.Empty)
		{
			Organization child = _organizationRepository.ValidateId(_language, organizations, organizationId);
			newOrgName = OrganizationTool.GetOrganizationFullName(child, organizations);
		}
		if (_userExtendService != null)
		{
			await _userExtendService.ValidateAsync(new CMSExtraPropertyValidationContext<Guid?>(user));
		}
		UserWithId userWithId = new UserWithId(user);
		userWithId.Id = id;
		DateTime now = DateTime.Now;
		await ExcuteUpdateUsers(new List<UserWithId> { userWithId }, now);
		ModuleLogAddDTO moduleLogAddDTO = new ModuleLogAddDTO
		{
			RecordTime = now,
			UserName = _userName,
			ModuleKey = "ModuleKey:userManagement",
			Target = user.UserName,
			Type = LogType.Modify,
			DynamicParamList = new List<ModuleLogDynamicParam>()
		};
		if (user.UserName != oldUser.UserName)
		{
			moduleLogAddDTO.DynamicParamList.Add(new ModuleLogDynamicParam
			{
				Key = "LogManagement:UserName",
				OldValues = new string[1] { oldUser.UserName },
				NewValues = new string[1] { user.UserName }
			});
		}
		if (user.Name != oldUser.Name)
		{
			moduleLogAddDTO.DynamicParamList.Add(new ModuleLogDynamicParam
			{
				Key = "LogManagement:Name",
				OldValues = new string[1] { oldUser.Name },
				NewValues = new string[1] { user.Name }
			});
		}
		if (newOrgName != oldOrgName)
		{
			moduleLogAddDTO.DynamicParamList.Add(new ModuleLogDynamicParam
			{
				Key = "LogManagement:OrgName",
				OldValues = new string[1] { oldOrgName },
				NewValues = new string[1] { newOrgName }
			});
		}
		if (!Enumerable.SequenceEqual(newRoleNames, oldRoleNames))
		{
			moduleLogAddDTO.DynamicParamList.Add(new ModuleLogDynamicParam
			{
				Key = "LogManagement:UserRoles",
				OldValues = oldRoleNames,
				NewValues = newRoleNames
			});
		}
		if (user.PhoneNumber != oldUser.PhoneNumber)
		{
			moduleLogAddDTO.DynamicParamList.Add(new ModuleLogDynamicParam
			{
				Key = "AuthorityManagement:GridPhoneNumber",
				OldValues = new string[1] { oldUser.PhoneNumber },
				NewValues = new string[1] { user.PhoneNumber }
			});
		}
		if (user.Email != oldUser.Email)
		{
			moduleLogAddDTO.DynamicParamList.Add(new ModuleLogDynamicParam
			{
				Key = "AuthorityManagement:GridEmail",
				OldValues = new string[1] { oldUser.Email },
				NewValues = new string[1] { user.Email }
			});
		}
		if (user.CardNumber != oldUser.CardNumber)
		{
			moduleLogAddDTO.DynamicParamList.Add(new ModuleLogDynamicParam
			{
				Key = "AuthorityManagement:GridCarNumber",
				OldValues = new string[1] { oldUser.CardNumber },
				NewValues = new string[1] { user.CardNumber }
			});
		}
		foreach (CMSExtraPropertyConfig item in _userExtendConfig.GetExtraPropertyConfigs() ?? new List<CMSExtraPropertyConfig>())
		{
			string value = item.GetValue(user);
			string value2 = item.GetValue(oldUser);
			if (!value.IsNullOrWhiteSpace() && !value2.IsNullOrWhiteSpace() && value2 != value)
			{
				moduleLogAddDTO.DynamicParamList.Add(new ModuleLogDynamicParam
				{
					Key = (item.LanguageRootKey.IsNullOrWhiteSpace() ? item.Name : _language[item.LanguageRootKey, Array.Empty<object>()]),
					OldValues = new string[1] { value2 },
					NewValues = new string[1] { value }
				});
			}
		}
		if (moduleLogAddDTO.DynamicParamList.Count > 0)
		{
			return moduleLogAddDTO;
		}
		return null;
	}

	[Transactional]
	public async Task<ModuleLogAddDTO> DeleteUser(Guid id)
	{
		CMSUser user = await _userRepository.ValidateId(_language, id);
		await _userRepository.DeleteAsync(user);
		await _userRoleRepository.DeleleByUserIdAsync(id);
		await _passwordHistoryRepository.DeleteByUserAsync(id);
		return new ModuleLogAddDTO
		{
			RecordTime = DateTime.Now,
			UserName = _userName,
			ModuleKey = "ModuleKey:userManagement",
			Target = user.UserName,
			Type = LogType.Delete,
			DynamicParamList = new List<ModuleLogDynamicParam>
			{
				new ModuleLogDynamicParam
				{
					Key = "LogManagement:DeleteUser"
				}
			}
		};
	}

	public async Task<string> GetPasswordToken(Guid id)
	{
		CMSUser cMSUser = await _userRepository.FindAsync(id);
		if (cMSUser != null)
		{
			return await _userManager.GeneratePasswordResetTokenAsync(cMSUser);
		}
		ArgumentValidate.ThrowUserNotExistException(_language);
		return string.Empty;
	}

	public async Task<string> GetPasswordToken(Guid id, UserPasswordDTO userPwd)
	{
		CMSUser user = await _userRepository.FindAsync(id);
		if (user != null)
		{
			if ((await _userLoginService.CheckPasswordByNameAsync(userPwd.Identity, user.UserName, userPwd.Password)).ResultTypes != UserLoginResultTypes.Succeed)
			{
				ArgumentValidate.ThrowOldPasswordErrorException(_language);
				return string.Empty;
			}
			return await _userManager.GeneratePasswordResetTokenAsync(user);
		}
		ArgumentValidate.ThrowUserNotExistException(_language);
		return string.Empty;
	}

	public async Task<ModuleLogAddDTO> ResetPassword(Guid id, UserResetPasswordDTO userPwd)
	{
		CMSUser user = await _userRepository.ValidateId(_language, id);
		ValidateIdentityEmpty(userPwd.Identity);
		string password = await ValidatePassword(userPwd.Password, userPwd.Identity);
		ValidateTokenEmpty(userPwd.Token);
		await ValidatePlainPassword(password);
		await ValidateSameAsHistory(user, password);
		await _userRepository.ResetPasswordAsync(id, userPwd.Token, password);
		user = await _userRepository.FindAsync(id);
		await _passwordHistoryRepository.AddAsync(new PasswordHistory
		{
			UserId = id,
			PasswordHash = user.PasswordHash,
			UpdateTime = user.PasswordUpdateTime.Value
		});
		return new ModuleLogAddDTO
		{
			RecordTime = DateTime.Now,
			UserName = _userName,
			ModuleKey = "ModuleKey:userManagement",
			Target = user.UserName,
			Type = LogType.ResetPassword,
			DynamicParamList = new List<ModuleLogDynamicParam>
			{
				new ModuleLogDynamicParam
				{
					Key = "LogManagement:ResetUserPwd"
				}
			}
		};
	}

	public async Task ValidatePlainPassword(UserPasswordDTO userPwd)
	{
		ValidateIdentityEmpty(userPwd.Identity);
		await ValidatePlainPassword(await ValidatePassword(userPwd.Password, userPwd.Identity));
	}

	public async Task<ModuleLogAddDTO> LockUser(Guid id)
	{
		CMSUser user = await _userRepository.FindAsync(id);
		if (user == null)
		{
			throw new CMSArgumentException(_language["AuthorityManagement:UserNotExist", Array.Empty<object>()]);
		}
		user.Locked = true;
		user.LockTime = DateTime.Now;
		await _userRepository.UpdateAsync(user);
		return new ModuleLogAddDTO
		{
			RecordTime = DateTime.Now,
			UserName = _userName,
			ModuleKey = "ModuleKey:userManagement",
			Target = user.UserName,
			Type = LogType.Lock,
			DynamicParamList = new List<ModuleLogDynamicParam>
			{
				new ModuleLogDynamicParam
				{
					Key = "LogManagement:LockUser"
				}
			}
		};
	}

	public async Task<ModuleLogAddDTO> UnlockUser(Guid id)
	{
		CMSUser user = await _userRepository.FindAsync(id);
		if (user == null)
		{
			throw new CMSArgumentException(_language["AuthorityManagement:UserNotExist", Array.Empty<object>()]);
		}
		if (!user.Locked)
		{
			throw new CMSArgumentException(_language["AuthorityManagement:UserNotLocked", Array.Empty<object>()]);
		}
		user.Locked = false;
		user.LockTime = null;
		await _userRepository.UpdateAsync(user);
		return new ModuleLogAddDTO
		{
			RecordTime = DateTime.Now,
			UserName = _userName,
			ModuleKey = "ModuleKey:userManagement",
			Target = user.UserName,
			Type = LogType.Unlock,
			DynamicParamList = new List<ModuleLogDynamicParam>
			{
				new ModuleLogDynamicParam
				{
					Key = "LogManagement:UnlockUser"
				}
			}
		};
	}

	public Task<Stream> ExportUsers(out ModuleLogAddDTO? log)
	{
		log = null;
		List<CMSExtraPropertyConfig> list = _userExtendConfig?.GetExtraPropertyConfigs() ?? new List<CMSExtraPropertyConfig>();
		List<string> list2 = new List<string>
		{
			_language["AuthorityManagement:GridName", Array.Empty<object>()],
			_language["AuthorityManagement:GridUserName", Array.Empty<object>()],
			_language["AuthorityManagement:GridPassword", Array.Empty<object>()],
			_language["AuthorityManagement:GridOrg", Array.Empty<object>()],
			_language["AuthorityManagement:GridUserRights", Array.Empty<object>()],
			_language["AuthorityManagement:GridPhoneNumber", Array.Empty<object>()],
			_language["AuthorityManagement:GridEmail", Array.Empty<object>()],
			_language["AuthorityManagement:GridCarNumber", Array.Empty<object>()]
		};
		list2.AddRange(list.Select((CMSExtraPropertyConfig e) => e.Name));
		List<Dictionary<byte, string>> list3 = new List<Dictionary<byte, string>>();
		list3.Add(new Dictionary<byte, string>(list2.Select((string e, int index) => new KeyValuePair<byte, string>((byte)index, (index == 0) ? _language["AuthorityManagement:Instruction", Array.Empty<object>()] : string.Empty))));
		list3.Add(new Dictionary<byte, string>(list2.Select((string e, int index) => new KeyValuePair<byte, string>((byte)index, e))));
		IEnumerable<UserGetDTO> enumerable = from l in GetAllUsers().GetAwaiter().GetResult()
			where l.UserName != "SuperAdmin" && l.UserName != "Tourist"
			select l;
		if (enumerable.Count() > 0)
		{
			IEnumerable<Organization> result = _organizationRepository.GetAllAsync().GetAwaiter().GetResult();
			foreach (UserGetDTO item in enumerable)
			{
				Dictionary<byte, string> dictionary = new Dictionary<byte, string>();
				dictionary[0] = item.Name;
				dictionary[1] = item.UserName;
				dictionary[2] = string.Empty;
				dictionary[3] = OrganizationTool.GetOrganizationFullName(item.OrganizationId, result);
				dictionary[4] = item.RolesDisplay;
				dictionary[5] = item.PhoneNumber;
				dictionary[6] = item.Email;
				dictionary[7] = item.CardNumber;
				byte b = (byte)dictionary.Count;
				foreach (CMSExtraPropertyConfig item2 in list)
				{
					dictionary.Add(b++, item2.GetDisplayTxtValue(item));
				}
				list3.Add(dictionary);
			}
			log = new ModuleLogAddDTO
			{
				RecordTime = DateTime.Now,
				UserName = _userName,
				ModuleKey = "ModuleKey:userManagement",
				Target = _language["ModuleKey:userManagement", Array.Empty<object>()],
				Type = LogType.Export,
				DynamicParamList = new List<ModuleLogDynamicParam>
				{
					new ModuleLogDynamicParam
					{
						Key = "LogManagement:ExportUsers"
					}
				}
			};
		}
		MemoryStream memoryStream = new MemoryStream();
		memoryStream.SaveAs(list3, printHeader: false, "Sheet1", ExcelType.XLSX, new OpenXmlConfiguration
		{
			TableStyles = TableStyles.None,
			AutoFilter = false
		});
		memoryStream.Seek(0L, SeekOrigin.Begin);
		return Task.FromResult((Stream)memoryStream);
	}

	[Transactional]
	public async Task<ModuleLogAddDTO?> ImportUsers(IList<IFormFile> files)
	{
		if (files == null || Enumerable.Count(files) == 0)
		{
			throw new CMSArgumentException(_language["AuthorityManagement:FileCannotBeEmpty", Array.Empty<object>()]);
		}
		DateTime updateTime = DateTime.Now;
		using MemoryStream stream = new MemoryStream();
		await files[0].CopyToAsync(stream);
		stream.Seek(0L, SeekOrigin.Begin);
		List<IDictionary<string, object>> rows = stream.Query().Skip(2).Cast<IDictionary<string, object>>()
			.ToList();
		List<Guid> returnIds = new List<Guid>();
		if (rows.Count == 0)
		{
			return null;
		}
		string column0 = "A";
		string column1 = "B";
		string column2 = "C";
		string column3 = "D";
		string column4 = "E";
		string column5 = "F";
		string column6 = "G";
		string column7 = "H";
		List<CMSUser> users = (await _userRepository.GetAllAsync()).ToList();
		IEnumerable<CMSRole> roles = await _roleRepository.GetAllAsync();
		IEnumerable<Organization> organizations = await _organizationRepository.GetAllAsync();
		List<UserWithId> addList = new List<UserWithId>();
		List<UserWithId> updateList = new List<UserWithId>();
		List<CMSExtraPropertyConfig> extraPropertyConfigs = _userExtendConfig?.GetExtraPropertyConfigs() ?? new List<CMSExtraPropertyConfig>();
		HashSet<string> usernames = new HashSet<string>();
		foreach (IDictionary<string, object> row in rows)
		{
			row.TryGetValue(column0, out var value);
			string name = value?.ToString();
			ValidateNameEmpty(name);
			name = name.Replace(" ", string.Empty);
			row.TryGetValue(column1, out var value2);
			string userName = value2?.ToString();
			ValidateUserNameEmpty(userName);
			userName = userName.Replace(" ", string.Empty);
			if (!usernames.Add(userName))
			{
				throw new CMSArgumentException(_language["AuthorityManagement:UserNameDuplicated", new object[1] { userName }]);
			}
			if (userName == "SuperAdmin" || userName == "Tourist")
			{
				ArgumentValidate.ThrowUserNameNotAllowedException(_language);
			}
			Guid orgId = ProcessImportOrgId(row, column3, organizations);
			List<Guid> roleIds = ProcessImportRoleIds(row, column4, roles);
			row.TryGetValue(column5, out var value3);
			string phone = value3?.ToString()?.Trim();
			row.TryGetValue(column6, out var value4);
			string email = value4?.ToString()?.Trim();
			row.TryGetValue(column7, out var value5);
			string carNumber = value5?.ToString()?.Trim();
			row.TryGetValue(column2, out var value6);
			string password = value6?.ToString();
			CMSUser cMSUser = users.SingleOrDefault((CMSUser l) => l.UserName == userName);
			UserWithId userWithId;
			if (cMSUser == null)
			{
				await ValidatePassword(password);
				userWithId = new UserWithId
				{
					Id = Guid.NewGuid(),
					Name = name,
					UserName = userName,
					OrganizationId = orgId,
					RoleIds = roleIds,
					Password = password,
					PhoneNumber = phone,
					Email = email,
					CardNumber = carNumber
				};
				returnIds.Add(userWithId.Id);
				addList.Add(userWithId);
			}
			else
			{
				userWithId = new UserWithId
				{
					Id = cMSUser.Id,
					Name = name,
					UserName = userName,
					OrganizationId = orgId,
					RoleIds = roleIds,
					PhoneNumber = phone,
					Email = email,
					CardNumber = carNumber
				};
				if (!string.IsNullOrWhiteSpace(password))
				{
					userWithId.Password = password;
				}
				returnIds.Add(cMSUser.Id);
				updateList.Add(userWithId);
				users.Remove(cMSUser);
			}
			int num = 1;
			foreach (CMSExtraPropertyConfig item in extraPropertyConfigs)
			{
				if (row.TryGetValue(((char)(column7[0] + num++)).ToString(), out var value7))
				{
					item.SetValue(userWithId, value7?.ToString());
				}
			}
			if (_userExtendService != null)
			{
				await _userExtendService.ValidateAsync(new CMSExtraPropertyValidationContext<Guid?>(userWithId)
				{
					FromImport = true
				});
			}
		}
		await ExcuteAddUsers(addList, updateTime);
		await ExcuteUpdateUsers(updateList, updateTime);
		List<CMSUser> list = users.Where((CMSUser l) => l.UserName != "SuperAdmin" && l.UserName != "Tourist").ToList();
		foreach (CMSUser item2 in list)
		{
			await DeleteUser(item2.Id);
		}
		return new ModuleLogAddDTO
		{
			RecordTime = DateTime.Now,
			UserName = _userName,
			ModuleKey = "ModuleKey:userManagement",
			Target = _language["ModuleKey:userManagement", Array.Empty<object>()],
			Type = LogType.Import,
			DynamicParamList = new List<ModuleLogDynamicParam>
			{
				new ModuleLogDynamicParam
				{
					Key = "LogManagement:ImportUsers"
				}
			}
		};
	}

	private void ValidateIdentityEmpty(string? identity)
	{
		if (string.IsNullOrEmpty(identity))
		{
			throw new CMSArgumentException(_language["AuthorityManagement:PwdIdentityCannotBeEmpty", Array.Empty<object>()]);
		}
	}

	private async Task<string> ValidatePassword(string? passwordHash, string? identity = null)
	{
		if (string.IsNullOrEmpty(passwordHash))
		{
			throw new CMSArgumentException(_language["AuthorityManagement:PwdCannotBeEmpty", Array.Empty<object>()]);
		}
		if (identity != null)
		{
			try
			{
				return await ((AsymmetricLoginService<AsymmetricFullKey>)(object)_userLoginService).DecryptAsync(identity, passwordHash);
			}
			catch (Exception)
			{
				throw new CMSArgumentException(_language["AuthorityManagement:DecryptPasswordError", Array.Empty<object>()]);
			}
		}
		return passwordHash;
	}

	private async Task ValidatePlainPassword(string password)
	{
		StringBuilder errorMessage = new StringBuilder();
		PasswordPolicyDto passwordPolicyDto = await GetPasswordPolicy();
		if (password.Length < passwordPolicyDto.MinLength || password.Length > passwordPolicyDto.MaxLength)
		{
			errorMessage.Append(_language["AuthorityManagement:PwdLengthError", new object[2] { passwordPolicyDto.MinLength, passwordPolicyDto.MaxLength }]);
		}
		string text = ValidatePasswordContains(password, passwordPolicyDto);
		if (text != null)
		{
			if (errorMessage.Length > 0)
			{
				errorMessage.AppendLine(",");
			}
			errorMessage.Append(text);
		}
		if (passwordPolicyDto.DisableSequentialOrSame && HasSequentialOrSameCharacters(password))
		{
			if (errorMessage.Length > 0)
			{
				errorMessage.AppendLine(",");
			}
			errorMessage.Append(_language["AuthorityManagement:PwdCannotContainSequentialOrSame", Array.Empty<object>()]);
		}
		if (errorMessage.Length > 0)
		{
			throw new CMSArgumentException(errorMessage.ToString());
		}
	}

	private string? ValidatePasswordContains(string password, PasswordPolicyDto policy)
	{
		List<string> list = new List<string>();
		if (policy.CharacterTypes.Contains(PasswordCharacterType.Digit) && !password.Any(char.IsDigit))
		{
			list.Add(_language["AuthorityManagement:PwdDigit", Array.Empty<object>()]);
		}
		if (policy.CharacterTypes.Contains(PasswordCharacterType.Lowercase) && policy.CharacterTypes.Contains(PasswordCharacterType.Uppercase) && !password.Any(char.IsLower) && !password.Any(char.IsUpper))
		{
			list.Add(_language["AuthorityManagement:PwdLetter", Array.Empty<object>()]);
		}
		else if (policy.CharacterTypes.Contains(PasswordCharacterType.Lowercase) && !password.Any(char.IsLower))
		{
			list.Add(_language["AuthorityManagement:PwdLowercase", Array.Empty<object>()]);
		}
		else if (policy.CharacterTypes.Contains(PasswordCharacterType.Uppercase) && !password.Any(char.IsUpper))
		{
			list.Add(_language["AuthorityManagement:PwdUppercase", Array.Empty<object>()]);
		}
		if (policy.CharacterTypes.Contains(PasswordCharacterType.Special) && !password.Any(char.IsPunctuation))
		{
			list.Add(_language["AuthorityManagement:PwdSpecial", Array.Empty<object>()]);
		}
		if (list.Count == 0)
		{
			return null;
		}
		string key = $"AuthorityManagement:PwdMustContain{list.Count}";
		return _language[key, ((IEnumerable<object>)list).ToArray()];
	}

	private async Task ValidateSameAsHistory(CMSUser user, string password)
	{
		PasswordPolicyDto policy = await GetPasswordPolicy();
		if (!policy.DisableSameAsHistory)
		{
			return;
		}
		foreach (PasswordHistory item in await _passwordHistoryRepository.GetLatestListAsync(user.Id, policy.HistoryCount))
		{
			user.PasswordHash = item.PasswordHash;
			if (await _userManager.CheckPasswordAsync(user, password))
			{
				throw new CMSArgumentException(_language["AuthorityManagement:PwdCannotSameAsHistory", new object[1] { policy.HistoryCount }]);
			}
		}
	}

	private void ValidateTokenEmpty(string? token)
	{
		if (string.IsNullOrEmpty(token))
		{
			throw new CMSArgumentException(_language["AuthorityManagement:PwdTokenCannotBeEmpty", Array.Empty<object>()]);
		}
	}

	private void ValidateNameEmpty(string? name)
	{
		if (string.IsNullOrEmpty(name) || name.Trim().Length == 0)
		{
			ArgumentValidate.ThrowNameEmptyException(_language);
		}
	}

	private void ValidateUserNameEmpty(string? name)
	{
		if (string.IsNullOrEmpty(name) || name.Trim().Length == 0)
		{
			ArgumentValidate.ThrowUserNameEmptyException(_language);
		}
	}

	private void SetUserRoles(UserGetDTO dto, CMSUser item, IEnumerable<CMSRole> roles, IEnumerable<CMSUserRole> userRoles)
	{
		List<CMSRole> source = (from role in roles
			join userRole in userRoles on role.Id equals userRole.RoleId
			where userRole.UserId == item.Id
			select role).ToList();
		dto.RoleIds = source.Select((CMSRole l) => l.Id).ToList();
		dto.RolesDisplay = string.Join(";", source.Select((CMSRole l) => l.Name));
	}

	private void SetUserOrganization(UserGetDTO dto, CMSUser item, IEnumerable<Organization> organizations)
	{
		dto.OrganizationId = item.OrganizationId;
		dto.OrganizationDisplayName = OrganizationTool.GetOrganizationFullName(item.OrganizationId, organizations);
	}

	private List<Guid> ProcessImportRoleIds(IDictionary<string, object?> row, string key, IEnumerable<CMSRole> roles)
	{
		List<Guid> list = new List<Guid>();
		row.TryGetValue(key, out object value);
		string text = value?.ToString();
		if (!string.IsNullOrEmpty(text))
		{
			string[] array = text.Split(';');
			foreach (string item in array)
			{
				if (string.IsNullOrEmpty(item))
				{
					ArgumentValidate.ThrowRoleNameEmptyException(_language);
				}
				if (item == "Tourist")
				{
					list.Add(Guid.Parse("1A52780A-C7AC-436C-8EDE-AEC80F8E6631"));
					continue;
				}
				CMSRole cMSRole = roles.SingleOrDefault((CMSRole l) => l.Name == item);
				if (cMSRole == null)
				{
					ArgumentValidate.ThrowRoleNotExistException(_language);
				}
				list.Add(cMSRole.Id);
			}
		}
		return list;
	}

	private Guid ProcessImportOrgId(IDictionary<string, object?> row, string key, IEnumerable<Organization> organizations)
	{
		Guid result = Guid.Empty;
		row.TryGetValue(key, out object value);
		string text = value?.ToString();
		if (!string.IsNullOrEmpty(text))
		{
			Organization organization = null;
			string[] array = text.Split('/');
			int i;
			for (i = 0; i < array.Length; i++)
			{
				if (string.IsNullOrEmpty(array[i]))
				{
					ArgumentValidate.ThrowOrganizationNotExistException(_language, text);
				}
				Organization organization2 = organizations.SingleOrDefault((Organization l) => l.Name == array[i]);
				if (organization2 == null)
				{
					ArgumentValidate.ThrowOrganizationNotExistException(_language, text);
				}
				if (organization == null && organization2.ParentId != Guid.Empty)
				{
					ArgumentValidate.ThrowOrganizationNotExistException(_language, text);
				}
				if (organization != null && (organization2.ParentId == Guid.Empty || organization2.ParentId != organization.Id))
				{
					ArgumentValidate.ThrowOrganizationNotExistException(_language, text);
				}
				organization = organization2;
				result = organization2.Id;
			}
		}
		return result;
	}

	private async Task ExcuteAddUsers(List<UserWithId> users, DateTime updateTime)
	{
		int sort = await _userRepository.GetMaxSortAsync();
		foreach (UserWithId user in users)
		{
			CMSUser addUser = new CMSUser
			{
				Id = user.Id,
				Name = user.Name,
				OrganizationId = (user.OrganizationId ?? Guid.Empty),
				PasswordHash = user.Password,
				UserName = user.UserName,
				UpdateTime = updateTime,
				PasswordUpdateTime = updateTime,
				HasUpdatePassword = false,
				Sort = sort++,
				ExtraProperties = user.ExtraProperties,
				PhoneNumber = user.PhoneNumber,
				Email = user.Email,
				CardNumber = user.CardNumber
			};
			List<CMSUserRole> list = new List<CMSUserRole>();
			if (user.RoleIds != null && user.RoleIds.Count > 0)
			{
				foreach (Guid roleId in user.RoleIds)
				{
					list.Add(new CMSUserRole
					{
						RoleId = roleId,
						UserId = addUser.Id
					});
				}
			}
			await _userRepository.AddAsync(addUser);
			if (list.Count > 0)
			{
				await _userRoleRepository.AddAsync(list);
			}
			await _passwordHistoryRepository.AddAsync(new PasswordHistory
			{
				UserId = addUser.Id,
				PasswordHash = addUser.PasswordHash,
				UpdateTime = addUser.PasswordUpdateTime.Value
			});
		}
	}

	private async Task ExcuteUpdateUsers(List<UserWithId> users, DateTime updateTime)
	{
		foreach (UserWithId user in users)
		{
			CMSUser updateUser = new CMSUser
			{
				Id = user.Id,
				Name = user.Name,
				OrganizationId = (user.OrganizationId ?? Guid.Empty),
				UserName = user.UserName,
				ExtraProperties = user.ExtraProperties,
				PhoneNumber = user.PhoneNumber,
				Email = user.Email,
				CardNumber = user.CardNumber,
				UpdateTime = updateTime
			};
			Dictionary<Guid, CMSUserRole> dictionary = (await _userRoleRepository.GetByUserIdAsync(user.Id)).ToDictionary((CMSUserRole l) => l.RoleId);
			Dictionary<Guid, bool> dictionary2 = user.RoleIds?.ToDictionary((Guid l) => l, (Guid l) => true) ?? new Dictionary<Guid, bool>();
			List<CMSUserRole> addList = new List<CMSUserRole>();
			foreach (Guid key in dictionary2.Keys)
			{
				if (!dictionary.ContainsKey(key))
				{
					addList.Add(new CMSUserRole
					{
						RoleId = key,
						UserId = updateUser.Id
					});
				}
			}
			List<CMSUserRole> deleteList = new List<CMSUserRole>();
			foreach (KeyValuePair<Guid, CMSUserRole> item in dictionary)
			{
				if (!dictionary2.ContainsKey(item.Key))
				{
					deleteList.Add(new CMSUserRole
					{
						RoleId = item.Key,
						UserId = item.Value.UserId
					});
				}
			}
			await _userRepository.UpdateAsync(updateUser, updateTime);
			await _userRoleRepository.UpdateAsync(addList, deleteList);
			if (!string.IsNullOrEmpty(user.Password))
			{
				updateUser = await _userRepository.FindAsync(updateUser.Id);
				string token = await _userManager.GeneratePasswordResetTokenAsync(updateUser);
				await _userRepository.ResetPasswordAsync(user.Id, token, user.Password);
			}
		}
	}

	private async Task<PasswordPolicyDto> GetPasswordPolicy()
	{
		ViewSettings viewSettings = await (from x in _configDbContext.Set<ViewSettings>()
			where x.Key == "passwordPolicy"
			select x).FirstOrDefaultAsync();
		if (viewSettings != null)
		{
			return JsonConvert.DeserializeObject<PasswordPolicyDto>(viewSettings.Value, SettingSerializerOptions);
		}
		return new PasswordPolicyDto
		{
			CharacterTypes = { PasswordCharacterType.Digit }
		};
	}

	private async Task<List<UserGetDTO>> ToDtoList(List<CMSUser> users)
	{
		List<UserGetDTO> list = new List<UserGetDTO>();
		if (users.Any())
		{
			IEnumerable<CMSRole> roles = await _roleRepository.GetAllAsync();
			IEnumerable<Organization> organizations = await _organizationRepository.GetAllAsync();
			IEnumerable<CMSUserRole> userRoles = await _userRoleRepository.GetAllAsync();
			foreach (CMSUser user in users)
			{
				UserGetDTO userGetDTO = new UserGetDTO();
				userGetDTO.Id = user.Id;
				userGetDTO.UserName = user.UserName;
				userGetDTO.Name = user.Name;
				userGetDTO.Locked = user.Locked;
				userGetDTO.ExtraProperties = user.ExtraProperties;
				userGetDTO.PhoneNumber = user.PhoneNumber;
				userGetDTO.Email = user.Email;
				userGetDTO.CardNumber = user.CardNumber;
				SetUserRoles(userGetDTO, user, roles, userRoles);
				SetUserOrganization(userGetDTO, user, organizations);
				list.Add(userGetDTO);
			}
			if (_userExtendService != null)
			{
				await _userExtendService.ProcessWhenQueryAsync(list);
			}
		}
		return list;
	}

	private static bool HasSequentialOrSameCharacters(string password)
	{
		for (int i = 0; i <= password.Length - 4; i++)
		{
			bool flag = true;
			for (int j = 1; j < 4; j++)
			{
				if (password[i + j] != password[i] + j)
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				return true;
			}
			bool flag2 = true;
			for (int k = 1; k < 4; k++)
			{
				if (password[i + k] != password[i])
				{
					flag2 = false;
					break;
				}
			}
			if (flag2)
			{
				return true;
			}
		}
		return false;
	}
}
