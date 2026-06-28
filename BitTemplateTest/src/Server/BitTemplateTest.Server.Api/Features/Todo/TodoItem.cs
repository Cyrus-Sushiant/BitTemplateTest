using BitTemplateTest.Server.Api.Features.Identity.Models;
using CommunityToolkit.Datasync.Server.EntityFrameworkCore;

namespace BitTemplateTest.Server.Api.Features.Todo;

public partial class TodoItem
    : BaseEntityTableData
{

    [Required]
    public string? Title { get; set; }
    public bool IsDone { get; set; }

    [ForeignKey(nameof(UserId))]
    public User? User { get; set; }
    public Guid UserId { get; set; }
}
