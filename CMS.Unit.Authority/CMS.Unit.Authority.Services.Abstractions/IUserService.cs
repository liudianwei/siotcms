using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using CMS.Unit.Authority.Models;
using CMS.Unit.Log.Models;
using Microsoft.AspNetCore.Http;

namespace CMS.Unit.Authority.Services.Abstractions;

public interface IUserService
{
	Task<UserGetDTO?> GetUser(Guid id);

	Task<IEnumerable<UserGetDTO>> GetAllUsers();

	Task<IEnumerable<UserGetDTO>> GetUsers(Guid? orgId, string? keyword);

	Task<(Guid, ModuleLogAddDTO)> AddUser(UserAddDTO user);

	Task<ModuleLogAddDTO?> UpdateUser(Guid id, UserUpdateDTO user);

	Task<ModuleLogAddDTO> DeleteUser(Guid id);

	Task<string> GetPasswordToken(Guid id, UserPasswordDTO userPwd);

	Task<string> GetPasswordToken(Guid id);

	Task<ModuleLogAddDTO> ResetPassword(Guid id, UserResetPasswordDTO userPwd);

	Task ValidatePlainPassword(UserPasswordDTO userPwd);

	Task<ModuleLogAddDTO> LockUser(Guid id);

	Task<ModuleLogAddDTO> UnlockUser(Guid id);

	Task<Stream> ExportUsers(out ModuleLogAddDTO? log);

	Task<ModuleLogAddDTO?> ImportUsers(IList<IFormFile> files);
}
