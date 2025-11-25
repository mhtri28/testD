namespace BlazorDotNet.Shared.Api;

public record DataResponse<T> : ApiResponseBase
{
    public T Data { get; init; }

    public DataResponse(int Status, string Message, T Data) 
        : base(Status, Message)
    {
        this.Data = Data;
    }
}