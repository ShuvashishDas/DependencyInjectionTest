public class GuidService : ITransientService, IScopedService, ISingletoneService
{
    private Guid _guid;

    public GuidService()
    {
        _guid = Guid.NewGuid();
        Console.WriteLine($"Creating new GuidService instance with GUID: {_guid}");
    }

    public Guid GetGuid()
    {
        return _guid;
    }
}