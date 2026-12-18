using CK.Auth;
using CK.Cris;

namespace CK.IO.Actor;

public partial interface ICheckUserNameAvailabilityCommand : ICommand<bool>, ICommandAuthNormal
{
    public int UserId { get; set; }
    public string UserName { get; set; }
}
