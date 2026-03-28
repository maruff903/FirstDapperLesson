using Domain.Modelse;

namespace Infrastructure.Interface;

public interface IMentors
{
    void AddMentors(Mentors mentors);
    List<Mentors> GetAllMentors();
    Mentors GetMentors(int mentorId);
    void UpdateMentors(Mentors mentors);
    void DeleteMentors(int mentortId);
}
