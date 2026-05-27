using System.Collections.Frozen;

namespace OnlyPrompt.Backend.Database
{
	public static class ModelConstants
	{
		public const int MaxSlugLength = 100;
		public const string UserRole = "user";
		public const string AdminRole = "admin";
		public const string SysAdminRole = "sys-admin";

		public static readonly FrozenSet<string> AllRoles = FrozenSet.Create(StringComparer.OrdinalIgnoreCase, UserRole, AdminRole, SysAdminRole);
	}
}
