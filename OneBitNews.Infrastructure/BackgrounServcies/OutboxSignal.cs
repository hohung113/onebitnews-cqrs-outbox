namespace OneBitNews.Infrastructure.BackgrounServcies
{
    public class OutboxSignal
    {
        public SemaphoreSlim Semaphore { get; } = new(0);
    }
}
