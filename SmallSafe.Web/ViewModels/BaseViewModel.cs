namespace SmallSafe.Web.ViewModels;

public abstract class BaseViewModel(HttpContext context, string? find = null, bool showGeneratePassword = true)
{
    public bool IsLoggedIn { get; init; } = context.User?.Identity?.IsAuthenticated ?? false;
    public string Find { get; init; } = find ?? "";
    public bool ShowGeneratePassword { get; init; } = showGeneratePassword;
}
