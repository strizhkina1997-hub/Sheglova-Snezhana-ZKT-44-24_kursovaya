namespace JiraMinimal.Data;

public class UserDepartment
{
    public int UserDepartmentId { get; set; }

    public string UserId { get; set; } = string.Empty;
    public int DepartmentId { get; set; }

   public virtual ApplicationUser User { get; set; } = null!;
public virtual Department Department { get; set; } = null!;

    public bool IsPrimary { get; set; }  
}