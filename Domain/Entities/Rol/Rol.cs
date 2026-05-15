using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Domain.Entities.Member;

namespace Domain.Entities.Rol;

public class Rol : BaseEntity
{
    public int Id { get; set; } 
    public string Name { get; set; } = String.Empty;
    public string Description { get; set; } = String.Empty;
    public ICollection<Member> Members { get; set; } = new HashSet<Member>();
}