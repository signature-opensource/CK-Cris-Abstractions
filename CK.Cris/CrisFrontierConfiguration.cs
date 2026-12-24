using CK.Core;
using System.Collections.Generic;

namespace CK.Cris;

/// <summary>
/// A frontier: a set of Poco compliant types whose roots are written (the commands, the Pocos allowed in a polymorphic
/// field), the Poco type system computing its closure. It is always an object:
/// <code>
/// "Frontier": { "Types": [ "*, CK.IO.UserManagement", "Public" ], "ExcludedTypes": [ "*, CK.IO.AppIdentity.Enlistment" ] }
/// </code>
/// An entry without a comma is a name: "AllExchangeable" (every exchangeable type), "None" (nothing), or a named
/// frontier of the App (see <see cref="CrisConfiguration.Frontiers"/>); an entry with a comma is an assembly qualified
/// type name (<c>"CK.IO.ICreateUserCommand, CK.IO.User"</c>) or the glob of an assembly (<c>"*, CK.IO.UserManagement"</c>:
/// its public and internal commands and Pocos, never the private ones). The frontier is the union of its
/// <see cref="Types"/> minus its <see cref="ExcludedTypes"/> (and the types that require them).
/// <para>
/// A frontier is a <see cref="ConfigurationLevel.Compile"/> value, read by the build only: it compiles a frontier into a
/// run time filter. Where it is written, the owner of the property says it (a remote's "CrisChannel", a client's "Cris",
/// the named frontiers).
/// </para>
/// </summary>
[ConfigurationModel( Defaults = DefaultsMode.Nearest )]
public sealed class CrisFrontierConfiguration : IConfigurationModel
{
    /// <summary>
    /// Gets the entries whose union is the frontier: names, assembly qualified type names, globs of assemblies
    /// (<c>"*, Assembly"</c>). A frontier without types is an error: "None" is the explicit empty one.
    /// </summary>
    [ConfigurationTypeNames]
    public IReadOnlyList<string> Types { get; init; } = [];

    /// <summary>
    /// Gets the entries removed from the union of the <see cref="Types"/>, with the types that require them.
    /// </summary>
    [ConfigurationTypeNames]
    public IReadOnlyList<string> ExcludedTypes { get; init; } = [];
}
