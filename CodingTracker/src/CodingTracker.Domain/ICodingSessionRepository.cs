namespace CodingTracker.Domain;

public interface ICodingSessionRepository
{

    Task<CodingSession?> GetByIdAsync(int id);
    //takes int id, returns CodingSession?
    Task<IReadOnlyList<CodingSession>> GetAllAsync();
    //returns IReadOnlyList<CodingSession>
    //IReadOnlyList is a built in .NET represents a list of items that callers can read/loop through, but can't accidentally call or ot remove from 
    Task<int> AddAsync(CodingSession codingSession);
    //returns id and takes CodingSession
    Task<bool> UpdateAsync(CodingSession codingSession);
    //returns bool, takes Coding Session that carrries its Id and times
    Task<bool> DeleteAsync(int id);
    
}
