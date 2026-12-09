using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CMS.Framework.Exceptions;
using CMS.Framework.Repository;
using CMS.Framework.Repository.EF;
using CMS.RuntimeDB;
using CMS.RuntimeDb.Models.Entities;
using CMS.Unit.Authority.Repository.Abstracstions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CMS.Unit.Authority.Repository;

public class UserRepository : RepositoryBase<CMSUser>, IUserRepository, IRepository<CMSUser>
{
	private readonly RuntimeDbContext _dbContext;

	private readonly UserManager<CMSUser> _userManager;

	public UserRepository(RuntimeDbContext dbContext, UserManager<CMSUser> userManager)
		: base((DbContext)dbContext)
	{
		_dbContext = dbContext;
		_userManager = userManager;
	}

	public async Task<int> GetMaxSortAsync()
	{
		CMSUser cMSUser = await (from l in _dbContext.Users.AsNoTracking()
			orderby l.Sort descending
			select l).FirstOrDefaultAsync();
		if (cMSUser == null)
		{
			return 1;
		}
		return cMSUser.Sort + 1;
	}

	public override async Task<CMSUser> AddAsync(CMSUser user)
	{
		ValidateResult(await _userManager.CreateAsync(user, user.PasswordHash));
		return user;
	}

	public async Task<CMSUser> AddOnlyAsync(CMSUser user)
	{
		await _dbContext.Users.AddAsync(user);
		await _dbContext.SaveChangesAsync();
		return user;
	}

	public async Task UpdateAsync(CMSUser model, DateTime updateTime)
	{
		CMSUser cMSUser = await _dbContext.Users.FindAsync(model.Id);
		if (cMSUser != null)
		{
			cMSUser.UserName = model.UserName;
			cMSUser.Name = model.Name;
			cMSUser.OrganizationId = model.OrganizationId;
			cMSUser.UpdateTime = updateTime;
			cMSUser.ExtraProperties = model.ExtraProperties;
			cMSUser.PhoneNumber = model.PhoneNumber;
			cMSUser.Email = model.Email;
			cMSUser.CardNumber = model.CardNumber;
			ValidateResult(await _userManager.UpdateAsync(cMSUser));
		}
	}

	public async Task<bool> ExistIdAsync(Guid id)
	{
		return await _dbContext.Users.AsNoTracking().AnyAsync((CMSUser l) => l.Id == id);
	}

	public async Task<bool> ExistUsernameAsync(string username)
	{
		return await _dbContext.Users.AsNoTracking().AnyAsync((CMSUser l) => l.UserName == username);
	}

	public async Task<bool> ExistUsernameAsync(string username, Guid id)
	{
		return await _dbContext.Users.AsNoTracking().AnyAsync((CMSUser l) => l.UserName == username && l.Id != id);
	}

	public async Task ResetPasswordAsync(Guid id, string token, string password)
	{
		CMSUser cMSUser = await _dbContext.Users.FindAsync(id);
		if (cMSUser != null)
		{
			await ResetPasswordAsync(cMSUser, token, password);
		}
	}

	public async Task ResetPasswordAsync(CMSUser user, string token, string password)
	{
		user.HasUpdatePassword = true;
		user.PasswordUpdateTime = DateTime.Now;
		ValidateResult(await _userManager.ResetPasswordAsync(user, token, password));
	}

	public async Task<IEnumerable<CMSUser>> GetByOrganizationAsync(Guid orgId)
	{
		return await EntityFrameworkQueryableExtensions.ToListAsync(from l in _dbContext.Users.AsNoTracking()
			where l.OrganizationId == orgId
			orderby l.Sort
			select l);
	}

	public async Task<IEnumerable<CMSUser>> GetByOrganizationsAsync(IEnumerable<Guid> orgIds)
	{
		return await EntityFrameworkQueryableExtensions.ToListAsync(from l in _dbContext.Users.AsNoTracking()
			where l.OrganizationId != null && orgIds.Contains(l.OrganizationId)
			orderby l.Sort
			select l);
	}

	private void ValidateResult(IdentityResult result)
	{
		if (!result.Succeeded)
		{
			throw new CMSArgumentException(string.Join(";", result.Errors.Select((IdentityError l) => l.Description)));
		}
	}
}
