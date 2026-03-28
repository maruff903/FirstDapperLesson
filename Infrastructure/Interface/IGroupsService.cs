using System.Text.RegularExpressions;
using Domain.Modelse;

namespace Infrastructure.Interface;

public interface IGroupsService
{
    void AddGroup(Groups groups);
    List<Groups> GetAllGroups();
    Groups GetGroups(int groupId);
    void UpdateGroup(Groups groups);
    void DeleteGroup(int groupId);
}
