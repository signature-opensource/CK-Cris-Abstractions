using CK.Core;
using System.Collections.Generic;

namespace CK.Cris;

/// <summary>
/// Directory that contains all the available events and commands in the context.
/// <para>
/// Registering it is enough: the Poco types that Cris always needs are registered with it.
/// </para>
/// </summary>
[CrisDirectoryEngine]
[AlsoRegisterType<ICrisPocoPart, CK.Cris.AmbientValues.IAmbientValues, ICrisResultError>]
[CK.Setup.ContextBoundDelegation( "CK.Setup.Cris.CrisDirectoryImpl, CK.Cris.Engine" )]
public abstract class CrisDirectory : ISingletonAutoService
{
    /// <summary>
    /// Gets the "Cris" tag.
    /// </summary>
    public readonly static CKTrait CrisTag = ActivityMonitor.Tags.Register( "Cris" );

    /// <summary>
    /// Infrastructure code not intended to be called by user code.
    /// </summary>
    /// <param name="models">The Cris types.</param>
    protected CrisDirectory( IReadOnlyList<ICrisPocoModel> models )
    {
        CrisPocoModels = models;
    }

    /// <summary>
    /// Gets all the Cris types indexed by their <see cref="ICrisPocoModel.CrisPocoIndex"/>.
    /// </summary>
    public IReadOnlyList<ICrisPocoModel> CrisPocoModels { get; }

}
