using Api.Grpc.IssueBoard.Data;
using Api.Grpc.IssueBoard.Mapping;
using Api.Grpc.IssueBoard.Protos;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using Microsoft.EntityFrameworkCore;

namespace Api.Grpc.IssueBoard.Services;

public class IssueService : Protos.IssueService.IssueServiceBase
{
    private readonly ILogger<IssueService> _logger;
    private readonly IssuesDbContext _dbContext;

    public IssueService(ILogger<IssueService> logger, IssuesDbContext dbContext)
    {
        _logger = logger;
        _dbContext = dbContext;
    }

    public override async Task<IssuesResponse> GetIssues(Empty request, ServerCallContext context)
    {
        var issues = await _dbContext.Issues
            .OrderByDescending(i => i.CreatedAt)
            .ToListAsync();

        var response = new IssuesResponse();
        response.Issues.AddRange(issues.Select(IssueMapper.ToDto));

        return response;
    }

    public override async Task<IssueDto> GetIssue(GetIssueRequest request, ServerCallContext context)
    {
        var issue = await _dbContext.Issues.FindAsync(request.Id);
        
        if (issue == null)
        {
            throw new RpcException(new Status(StatusCode.NotFound, $"Issue with ID {request.Id} not found"));
        }

        return IssueMapper.ToDto(issue);
    }

    public override async Task<IssueDto> CreateIssue(CreateIssueRequest request, ServerCallContext context)
    {
        var issue = IssueMapper.CreateFromRequest(request);
        
        _dbContext.Issues.Add(issue);
        await _dbContext.SaveChangesAsync();

        return IssueMapper.ToDto(issue);
    }

    public override async Task<IssueDto> UpdateIssue(UpdateIssueRequest request, ServerCallContext context)
    {
        var issue = await _dbContext.Issues.FindAsync(request.Id);
        
        if (issue == null)
        {
            throw new RpcException(new Status(StatusCode.NotFound, $"Issue with ID {request.Id} not found"));
        }

        IssueMapper.UpdateFromRequest(issue, request);
        await _dbContext.SaveChangesAsync();

        return IssueMapper.ToDto(issue);
    }

    public override async Task<Empty> DeleteIssue(DeleteIssueRequest request, ServerCallContext context)
    {
        var issue = await _dbContext.Issues.FindAsync(request.Id);
        
        if (issue == null)
        {
            throw new RpcException(new Status(StatusCode.NotFound, $"Issue with ID {request.Id} not found"));
        }

        _dbContext.Issues.Remove(issue);
        await _dbContext.SaveChangesAsync();

        return new Empty();
    }
}
