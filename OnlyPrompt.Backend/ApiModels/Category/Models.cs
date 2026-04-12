namespace OnlyPrompt.Backend.ApiModels.Category
{
	public record ApiCategory(Guid Id, string Name, string Slug, string? Description);
	public record ApiMinimalCategory(string Name, string Slug);
}
