using CK.Core;

namespace CK.Cris;

/// <summary>
/// The "Cris" configurable singleton of an App: the build time configuration of the commands and events of the App, its
/// named frontiers.
/// <para>
/// It is configured by the root key <c>"Cris"</c> of the App (it is its own configuration model), shared by the Apps of
/// a solution through the central <c>"Defaults": { "App": { "Cris": {...} } }</c> (an App's own entry of the same name
/// wins):
/// <code>
/// "Cris": {
///   "Frontiers": {
///     "Admin": [ "*, CK.IO.UserManagement", "Public" ],
///     "Public": { "Types": "AllExchangeable", "ExcludedTypes": [ "*, CK.IO.AppIdentity.Enlistment" ] }
///   }
/// }
/// </code>
/// It has no activation: it applies in every App whose type set holds it.
/// </para>
/// </summary>
[ConfigurableSingleton( "Cris" )]
public sealed class CrisConfiguration : IConfigurableSingletonAutoService
{
    /// <summary>
    /// Gets the named frontiers of the App: a frontier value by name. A frontier is a set of Poco compliant types whose
    /// roots are written (the commands, the Pocos allowed in a polymorphic field); the Poco type system computes its
    /// closure. Its value is <c>string|string[]|{ "Types", "ExcludedTypes" }</c>:
    /// <list type="bullet">
    ///   <item>an entry without a comma is a name: "AllExchangeable", "None", or another named frontier (no cycle);</item>
    ///   <item>an entry with a comma is an assembly qualified type name (<c>"CK.IO.ICreateUserCommand, CK.IO.User"</c>),
    ///   or the glob of an assembly (<c>"*, CK.IO.UserManagement"</c>: its public and internal commands and Pocos,
    ///   never the private ones);</item>
    ///   <item>a list is a union, <c>"ExcludedTypes"</c> removes its entries (and the types that require them) from the
    ///   union of the <c>"Types"</c>.</item>
    /// </list>
    /// "AllExchangeable" and "None" are reserved names. A named frontier is evaluated only in the Apps that reference it
    /// (with their own types), and compiled as the run time filter "Frontier:{Name}".
    /// <para>
    /// This is a <see cref="ConfigurationLevel.Compile"/> value read by the build only (CK.Cris.Engine): the channels
    /// receive the names of their compiled filters.
    /// </para>
    /// </summary>
    [Compile]
    public ImmutableConfigurationSection? Frontiers { get; init; }
}
