// Represents one workout session saved by the user
public class WorkoutEntry
{
    public string UserName { get; set; } = "";
    public DateTime Date { get; set; }
    public string Type { get; set; } = "";
    public int DurationMinutes { get; set; }
    public string Comment { get; set; } = "";

    // Result from ML model
    public string Sentiment { get; set; } = "";
}