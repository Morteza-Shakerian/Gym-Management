namespace GymManagement.Application;

public record MemberRequest(string FirstName, string LastName, string PhoneNumber, long TrainerId);