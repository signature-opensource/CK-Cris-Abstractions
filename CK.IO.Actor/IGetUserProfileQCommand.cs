using CK.Auth;
using CK.Cris;

namespace CK.IO.Actor;

public partial interface IGetUserProfileQCommand : ICommand<IUserProfile?>, ICommandAuthNormal
{
    public int UserId { get; set; }
}
