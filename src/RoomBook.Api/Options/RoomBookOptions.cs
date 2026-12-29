namespace RoomBook.Api.Options;

public class RoomBookOptions
{
    public const string Section = "RoomBook";

    /// <summary>The folder of the JSON data files, relative to the content root.</summary>
    public string DataFolder { get; set; } = "data";

    /// <summary>How many audit entries the audit endpoint returns at most.</summary>
    public int MaxAuditEntries { get; set; } = 100;
}
