namespace WhiteRoom.Client.Services;

public sealed class ViewNavigation
{
    public string Current { get; private set; } = "dashboard";
    public event Action<string>? Changed;

    public void Go(string view)
    {
        Current = view;
        Changed?.Invoke(view);
    }
}
