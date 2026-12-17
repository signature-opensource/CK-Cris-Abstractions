using CK.Core;
using CK.Cris;

namespace CK.Auth;

/// <summary>
/// Defines the <see cref="ActorId"/> field.
/// This is the most basic authentication related part: the only guaranty is that the actor identifier is the
/// current authenticated user, whatever its authentication level is (it may be expired).
/// <para>
/// Its ambient values (and the ones of the parts that extend it) are the <see cref="IAuthAmbientValues"/>: a command
/// that has this part brings them.
/// </para>
/// </summary>
[AlsoRegisterType<IAuthAmbientValues>]
public partial interface IAuthUnsafePart : ICrisPocoPart
{
    /// <summary>
    /// Gets or sets the actor identifier.
    /// </summary>
    [AmbientServiceValue( isSafe: true )]
    int? ActorId { get; set; }
}
