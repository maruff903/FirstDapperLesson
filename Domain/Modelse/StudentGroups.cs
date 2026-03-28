namespace Domain.Modelse;

public class StudentGroups
{
    public int StudentGroupId {get; set;}
    public int StudentId {get; set;}
    public int GroupId {get; set;}
    public StudentGroupStatus Status {get; set;}

}

public enum StudentGroupStatus
{
    Active,
    Removed,
    Finished
}

