namespace OneBitNews.Application.Common.Interfaces
{
    public interface IIntegrationEventHandler<TEvent>
    {
       // TEvent là generic type(kiểu tổng quát) — tức là bạn chưa chỉ định cụ thể kiểu dữ liệu, mà để “placeholder” để dùng lại cho nhiều loại event khác nhau.
        Task HandleAsync(TEvent @event, CancellationToken cancellationToken);
    }
}
