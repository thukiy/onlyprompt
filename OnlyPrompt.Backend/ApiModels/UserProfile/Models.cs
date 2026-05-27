namespace OnlyPrompt.Backend.ApiModels.UserProfile
{
	public record ApiUserProfile(string DisplayName, string Slug, string? Bio, string AvatarUrl, string? Specialities, double AverageRating, int Subscribers);
}
