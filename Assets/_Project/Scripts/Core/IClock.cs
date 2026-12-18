namespace GreenFields.Core
{
    public interface IClock { long Now { get; } }
    internal sealed class SystemClock : IClock
    {
        public long Now => System.DateTimeOffset.UtcNow.ToUnixTimeSeconds();
    }
}
