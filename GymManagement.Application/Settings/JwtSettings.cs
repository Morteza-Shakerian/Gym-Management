namespace GymManagement.Application;

public class JwtSettings
{
    public const string SectionName = "Jwt";

    public string Key { get; set; } = "";
    public string Issuer { get; set; } = "GymFlow";
    public string Audience { get; set; } = "GymFlowClient";
    public int AccessMinutes { get; set; } = 60;
    public int RefreshDays { get; set; } = 7;
}
