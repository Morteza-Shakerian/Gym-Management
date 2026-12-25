namespace GymManagement.Application;

public record RegisterRequest(string UserName, string Password, string GymName, string GymAddress);