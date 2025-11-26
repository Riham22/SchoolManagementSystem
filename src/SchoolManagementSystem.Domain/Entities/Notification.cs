using SchoolManagementSystem.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolManagementSystem.Domain.Entities;

public class Notification : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public UserRole RecipientRole { get; set; }
    public int? RecipientId { get; set; }
    public bool IsRead { get; set; }


    public User? Recipient { get; set; }
}