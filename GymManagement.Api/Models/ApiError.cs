namespace GymManagement.Api;

public record ApiError(string Message, Dictionary<string, string[]>? Errors);
