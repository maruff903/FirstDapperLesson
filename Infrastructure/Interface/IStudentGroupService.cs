using Domain.Modelse;

namespace Infrastructure.Interface;

public interface IStudentGroupService
{
    void AddStudentGroup(StudentGroups studentGroups);
    List<StudentGroups> GetAllStudentsGroup();
    void UpdateSrudentGroup(StudentGroups studentGroups);
    void DeleteStudentGroup(int  StudentGroupId);
}
