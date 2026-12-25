namespace GymManagement.Application;

public record DashboardDto(
    int TotalMembers,
    int ActiveMembers,
    int ActiveTrainers,
    int ActiveSubscriptions,
    int ExpiringSoon,
    int ExpiredSubscriptions);