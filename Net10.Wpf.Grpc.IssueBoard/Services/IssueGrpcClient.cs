using Api.Grpc.IssueBoard.Protos;
using Google.Protobuf.WellKnownTypes;
using Grpc.Net.Client;

namespace Net10.Wpf.Grpc.IssueBoard.Services;

public class IssueGrpcClient : IDisposable
{
    private readonly GrpcChannel _channel;
    private readonly IssueService.IssueServiceClient _client;

    public IssueGrpcClient(string serverAddress = "https://localhost:7200")
    {
        _channel = GrpcChannel.ForAddress(serverAddress);
        _client = new IssueService.IssueServiceClient(_channel);
    }

    public async Task<IssuesResponse> GetIssuesAsync()
    {
        return await _client.GetIssuesAsync(new Empty());
    }

    public async Task<IssueDto> GetIssueAsync(int id)
    {
        return await _client.GetIssueAsync(new GetIssueRequest { Id = id });
    }

    public async Task<IssueDto> CreateIssueAsync(CreateIssueRequest request)
    {
        return await _client.CreateIssueAsync(request);
    }

    public async Task<IssueDto> UpdateIssueAsync(UpdateIssueRequest request)
    {
        return await _client.UpdateIssueAsync(request);
    }

    public async Task DeleteIssueAsync(int id)
    {
        await _client.DeleteIssueAsync(new DeleteIssueRequest { Id = id });
    }

    public void Dispose()
    {
        _channel?.Dispose();
    }
}
