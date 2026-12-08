using CK.Core;
using System.Collections.Generic;

namespace CK.Cris;

/// <summary>
/// Directory that contains all the available events and commands in the context.
/// <para>
/// Registering it is enough: the Poco types that Cris always needs are registered with it.
/// </para>
/// <para>
/// Its content is generated: the engine (CK.Cris.Engine) emits the code that creates the directory of the App with its
/// models and provides it to the services, before anyone gets it (no reflection at run time).
/// </para>
/// </summary>
[CrisDirectoryEngine]
[AlsoRegisterType<ICrisPocoPart, CK.Cris.AmbientValues.IAmbientValues, ICrisResultError>]
public sealed class CrisDirectory : ISingletonAutoService
{
    /// <summary>
    /// Gets the "Cris" tag.
    /// </summary>
    public readonly static CKTrait CrisTag = ActivityMonitor.Tags.Register( "Cris" );

    /// <summary>
    /// Initializes an empty directory. The directory of an App is created by its generated code, with its models.
    /// </summary>
    public CrisDirectory()
    {
        CrisPocoModels = [];
    }

    // Called by the generated code of the App (an [UnsafeAccessor]).
    CrisDirectory( IReadOnlyList<ICrisPocoModel> models )
    {
        CrisPocoModels = models;
    }

    /// <summary>
    /// Gets all the Cris types indexed by their <see cref="ICrisPocoModel.CrisPocoIndex"/>.
    /// </summary>
    public IReadOnlyList<ICrisPocoModel> CrisPocoModels { get; }
}
