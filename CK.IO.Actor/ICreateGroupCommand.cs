using CK.Auth;
using CK.Cris;

namespace CK.IO.Actor;

public partial interface ICreateGroupCommand : ICommand<ICreateGroupCommandResult>, ICommandCurrentCulture, ICommandAuthNormal
{
}

public partial interface ICreateGroupCommandResult : IStandardResultPart
{
    public int GroupIdResult { get; set; }
}
