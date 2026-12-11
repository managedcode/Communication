using System.Runtime.ExceptionServices;
using ManagedCode.Communication.Orleans.Surrogates;
using Orleans;

namespace ManagedCode.Communication.Orleans.Converters;

/// <summary>
///     Orleans converter between <c>ForbiddenAccessException</c> and its serialization surrogate, so a denied
///     authenticated caller keeps its <c>403</c> meaning across grain calls.
/// </summary>
[RegisterConverter]
public sealed class ForbiddenAccessExceptionSurrogateConverter
    : IConverter<ForbiddenAccessException, ForbiddenAccessExceptionSurrogate>
{
    /// <summary>
    ///     Rebuilds the exception from its surrogate, keeping the remote stack trace.
    /// </summary>
    public ForbiddenAccessException ConvertFromSurrogate(in ForbiddenAccessExceptionSurrogate surrogate)
    {
        var exception = new ForbiddenAccessException(surrogate.Message, surrogate.InnerException);
        if (surrogate.StackTrace is { Length: > 0 } stackTrace)
        {
            ExceptionDispatchInfo.SetRemoteStackTrace(exception, stackTrace);
        }

        return exception;
    }

    /// <summary>
    ///     Converts the exception into its surrogate for serialization.
    /// </summary>
    public ForbiddenAccessExceptionSurrogate ConvertToSurrogate(in ForbiddenAccessException value)
    {
        return new ForbiddenAccessExceptionSurrogate(value.Message, value.StackTrace, value.InnerException);
    }
}
