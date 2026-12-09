namespace CMS.Framework.AspNetCore.Users;

public interface ICurrentUser
{
	string? UserId { get; set; }

	string? UserAccount { get; set; }
}
