using CK.Core;

namespace CK.Cris;

/// <summary>
/// Command or Event part that specifies the <see cref="CurrentCultureInfo"/>.
/// <para>
/// Its ambient value is the one of the <see cref="ICultureAmbientValues"/>: a command or an event that has this part
/// brings them.
/// </para>
/// </summary>
[AlsoRegisterType<ICultureAmbientValues>]
public partial interface ICurrentCulturePart : ICrisPocoPart
{
    /// <summary>
    /// Gets or sets the current culture name that must be used when handling
    /// an event or a command. When null, the currently available <see cref="CurrentCultureInfo"/> is
    /// not changed.
    /// </summary>
    [AmbientServiceValue]
    string? CurrentCultureName { get; set; }
}
