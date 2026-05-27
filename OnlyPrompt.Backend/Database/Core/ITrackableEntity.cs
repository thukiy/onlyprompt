namespace OnlyPrompt.Backend.Database.Core
{
	public interface ITrackableEntity 
	{
		public DateTime CreatedAt { get; set; }
		public DateTime UpdatedAt { get; set; }
	}
}
