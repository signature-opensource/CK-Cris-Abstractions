using CK.Auth;
using CK.Cris;

namespace CK.IO.Actor;

public partial interface ICreateUserCommand : ICommand<ICreateUserCommandResult>, ICommandCurrentCulture, ICommandAuthNormal
{
    public string UserName { get; set; }
}

public partial interface ICreateUserCommandResult : IStandardResultPart
{
    public int UserIdResult { get; set; }
    public string UserName { get; set; }
}
