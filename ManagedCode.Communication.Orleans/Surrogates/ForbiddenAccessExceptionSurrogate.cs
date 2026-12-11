using System;
using Orleans;

namespace ManagedCode.Communication.Orleans.Surrogates;

/// <summary>
///     Orleans serialization surrogate for <c>ForbiddenAccessException</c>.
/// </summary>
[GenerateSerializer]
public struct ForbiddenAccessExceptionSurrogate
{
    /// <summary>
    ///     Creates the surrogate from its parts.
    /// </summary>
    public ForbiddenAccessExceptionSurrogate(string message, string? stackTrace, Exception? innerException)
    {
        Message = message;
        StackTrace = stackTrace;
        InnerException = innerException;
    }

    /// <summary>
    ///     Exception message.
    /// </summary>
    [Id(0)] public string Message;
    /// <summary>
    ///     Stack trace captured where the exception was thrown.
    /// </summary>
    [Id(1)] public string? StackTrace;
    /// <summary>
    ///     Exception that caused the denial.
    /// </summary>
    [Id(2)] public Exception? InnerException;
}
