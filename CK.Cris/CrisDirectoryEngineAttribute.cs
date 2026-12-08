using CK.Core;
using System;

namespace CK.Cris;

/// <summary>
/// Binds <see cref="CrisDirectory"/> to its engine: its implementation (CK.Setup.Cris.CrisDirectoryEngineAttributeImpl
/// in CK.Cris.Engine) discovers the commands and the events of every App that contains the decorated type, collects
/// their handlers (the engine attributes of the handler methods) and checks them.
/// </summary>
[AttributeUsage( AttributeTargets.Class, AllowMultiple = false, Inherited = false )]
public sealed class CrisDirectoryEngineAttribute : EngineAttribute
{
    /// <summary>
    /// Initializes a new <see cref="CrisDirectoryEngineAttribute"/>.
    /// </summary>
    public CrisDirectoryEngineAttribute()
        : base( "CK.Setup.Cris.CrisDirectoryEngineAttributeImpl, CK.Cris.Engine" )
    {
    }
}
