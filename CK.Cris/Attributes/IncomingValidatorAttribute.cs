using CK.Core;
using System;
using System.Runtime.CompilerServices;

namespace CK.Cris;


/// <summary>
/// Decorates a method that is an incoming command (or <see cref="ICrisPocoPart"/> of a command) validator.
/// Incoming validators never apply to events: a validator of a part shared with events is ignored for the events.
/// The validator is called in the context of the endpoint that receives the command: it can use any ambient
/// or processwide singletons services (typically related to authentication, tenancy, culture, etc.).
/// <para>
/// For commands, using "execution" services that are close to the execution of the command, should be avoided:
/// to validate a command in the same Unit of Work as its execution, use <see cref="CommandHandlingValidatorAttribute"/> instead.
/// </para>
/// <para>
/// It brings the <see cref="CrisDirectory"/> in the App of its type (<see cref="AlsoRegisterTypeAttribute{T}"/>): an App
/// that has a handler always has the directory.
/// </para>
/// </summary>
[AlsoRegisterType<CrisDirectory>]
[AttributeUsage( AttributeTargets.Method, AllowMultiple = false, Inherited = false )]
public sealed class IncomingValidatorAttribute : EngineAttribute
{
    /// <summary>
    /// Initializes a new <see cref="IncomingValidatorAttribute"/>.
    /// </summary>
    /// <param name="fileName">Captures the source file name of the validator definition.</param>
    /// <param name="lineNumber">Captures the source line number of the validator definition.</param>
    public IncomingValidatorAttribute( [CallerFilePath] string? fileName = null, [CallerLineNumber] int lineNumber = 0 )
        : base( "CK.Setup.Cris.IncomingValidatorAttributeImpl, CK.Cris.Engine" )
    {
        FileName = fileName;
        LineNumber = lineNumber;
    }

    /// <summary>
    /// Gets the file name that defines this handler.
    /// </summary>
    public string? FileName { get; }

    /// <summary>
    /// Gets the line number that defines this handler.
    /// </summary>
    public int LineNumber { get; }

}
