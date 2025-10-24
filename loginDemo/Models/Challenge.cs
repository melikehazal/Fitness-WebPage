public class Challenge{
    public int ChallengeId { get; set; }
    public string? Title { get; set; }
    public string? Instructions { get; set; }
    public string? Category { get; set; }
    public string? Difficulty{get; set; }
    public DateTime StartDate { get; set; }
    
    public DateTime EndDate { get; set; }
    public bool IsDeleted { get; internal set; }
  
    
}