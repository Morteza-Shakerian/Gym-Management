namespace GymManagement.Application;

public record MemberDto(
    long Id,
    string FirstName,
    string LastName,
    string PhoneNumber,
    bool IsActive,
    long GymId,
    long TrainerId,
    string TrainerName,
    DateTime CreatedAt,
    DateTime? UpdatedAt);