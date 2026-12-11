using System;

namespace ManagedCode.Communication;

/// <summary>
///     Thrown when an authenticated caller is denied access to an operation.
/// </summary>
/// <remarks>
///     <para>
///         <see cref="UnauthorizedAccessException" /> maps to <c>401 Unauthorized</c>: the caller has not proven who it
///         is. This type maps to <c>403 Forbidden</c>: the caller is known, but its identity does not grant the
///         requested access.
///     </para>
///     <para>
///         It derives from <see cref="UnauthorizedAccessException" />, so existing access-denied handlers keep catching
///         it. The type is sealed because the Orleans integration serializes it by its exact type.
///     </para>
/// </remarks>
public sealed class ForbiddenAccessException : UnauthorizedAccessException
{
    private const string DefaultMessage = "Access to the requested operation is forbidden.";

    /// <summary>
    ///     Initializes a new instance with the default message.
    /// </summary>
    public ForbiddenAccessException()
        : base(DefaultMessage)
    {
    }

    /// <summary>
    ///     Initializes a new instance with a message.
    /// </summary>
    public ForbiddenAccessException(string? message)
        : base(message)
    {
    }

    /// <summary>
    ///     Initializes a new instance with a message and the exception that caused it.
    /// </summary>
    public ForbiddenAccessException(string? message, Exception? innerException)
        : base(message, innerException)
    {
    }
}
