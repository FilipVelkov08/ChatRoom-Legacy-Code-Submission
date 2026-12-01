using System.ComponentModel.DataAnnotations;
using static ChatRoom.Data.DataConstants;

namespace ChatRoom.Services.Models.ChatRoom;

public class ChatRoomFormModel
{
    [Required]
    [StringLength(MaxRoomName, MinimumLength = MinRoomName)]
    public string Name { get; set; } = string.Empty;
}
