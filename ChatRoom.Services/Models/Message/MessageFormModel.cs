using System.ComponentModel.DataAnnotations;
using static ChatRoom.Data.DataConstants;

namespace ChatRoom.Services.Models.Message;

public class MessageFormModel
{
    public string CurrentUser { get; init; } = string.Empty;

    [Required]
    [StringLength(MaxMessageContent, MinimumLength = MinMessageContent)]
    public string NewMessage { get; set; } = string.Empty;
}
