namespace OnlyPrompt.Backend.ApiModels.Category
{
	public record ApiCreateCategoryRequest(string Name, string? Slug, string? Description);
	public record ApiUpdateCategoryRequest(string? Name, string? Slug, string? Description);
}
