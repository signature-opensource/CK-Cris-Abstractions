using CK.Core;
using System.Collections.Generic;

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
///     "Admin": { "Types": [ "*, CK.IO.UserManagement", "Public" ] },
///     "Public": { "Types": [ "AllExchangeable" ], "ExcludedTypes": [ "*, CK.IO.AppIdentity.Enlistment" ] }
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
    /// Gets the named frontiers of the App, by name (see <see cref="CrisFrontierConfiguration"/>). A named frontier may
    /// reference another one (no cycle); "AllExchangeable" and "None" are reserved names. A named frontier is evaluated
    /// only in the Apps that reference it (with their own types), and compiled as the run time filter "Frontier:{Name}".
    /// <para>
    /// This is a <see cref="ConfigurationLevel.Compile"/> value read by the build only (CK.Cris.Engine): the channels
    /// receive the names of their compiled filters.
    /// </para>
    /// </summary>
    [Compile]
    public IReadOnlyDictionary<string, CrisFrontierConfiguration> Frontiers { get; init; } = new Dictionary<string, CrisFrontierConfiguration>();
}
