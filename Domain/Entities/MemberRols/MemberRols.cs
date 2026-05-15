
using Domain.Common;

namespace Domain.Entities.MemberRols;
public class MemberRols : BaseEntity
{
    public int MemberId { get; set; }
    public Member Member { get; set; } = new Member();
    public int RolId { get; set; }
    public Rol Rol { get; set; } = new Rol();
}