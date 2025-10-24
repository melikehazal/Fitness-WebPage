using System.ComponentModel.DataAnnotations.Schema;

namespace MyApp.Models{
public class Feedback
{
    public int Id { get; set; }
    public int ChallengeId { get; set; }
    public int Rating { get; set; }
    public string? Comments { get; set; }
    public string? Username { get; set; }
    public DateTime DateSubmitted { get; set; }
    [ForeignKey(nameof(ChallengeId))]
    public Challenge? Challenge { get; set; }
}
}