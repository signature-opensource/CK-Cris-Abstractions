using CK.Auth;
using CK.Cris;

namespace CK.IO.Actor;

public partial interface IDestroyUserCommand : ICommand<ICrisBasicCommandResult>, ICommandCurrentCulture, ICommandAuthNormal
{
    int UserId { get; set; }
}
