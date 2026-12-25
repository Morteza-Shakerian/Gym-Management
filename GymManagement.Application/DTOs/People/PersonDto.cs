namespace GymManagement.Application;

public record PersonDto(
    long Id,
    string FirstName,
    string LastName,
    string PhoneNumber,
    bool IsActive,
    long GymId,
    DateTime CreatedAt,
    DateTime? UpdatedAt);