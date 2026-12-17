using CK.Core;

namespace CK.IO.Actor;

public partial interface IUserProfile : IPoco
{
    public int UserId { get; set; }
    public string UserName { get; set; }
}
