using System.ComponentModel.DataAnnotations.Schema;
using WorkBridgeApplication.Models;

public class JobApplication
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int JobId { get; set; }
    public DateTime AppliedOn { get; set; }

    // Add Status
    [ForeignKey("UserId")]
    public User User { get; set; }
    public string Status { get; set; } = "In Progress"; // Default
    public Job Job { get; set; }
}
