using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using RoomBook.Api.Options;
using RoomBook.Core.Models;
using RoomBook.Core.Services;
using RoomBook.Core.Storage;

namespace RoomBook.Api.Controllers;

[ApiController]
[Route("api/reports")]
public class ReportsController : ControllerBase
{
    private readonly UsageReportService _usage;
    private readonly IAuditLog _audit;
    private readonly RoomBookOptions _options;

    public ReportsController(UsageReportService usage, IAuditLog audit, IOptions<RoomBookOptions> options)
    {
        _usage = usage;
        _audit = audit;
        _options = options.Value;
    }

    [HttpGet("usage")]
    public IReadOnlyList<UsageRow> GetUsage([FromQuery] DateTime from, [FromQuery] DateTime to) => _usage.Report(from, to);

    [HttpGet("audit")]
    public IReadOnlyList<AuditEntry> GetAudit([FromQuery] int count = 20) =>
        _audit.Recent(Math.Clamp(count, 1, _options.MaxAuditEntries));
}
