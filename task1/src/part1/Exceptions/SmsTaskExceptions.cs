using System;

namespace SmsTask.Exceptions;

/// <summary>
/// Thrown when the server returns a failure response.
/// </summary>
public class ServerException : Exception
{
    public string ServerErrorMessage { get; }
    public string Command { get; }

    public ServerException(string message, string serverErrorMessage, string command)
        : base(message)
    {
        ServerErrorMessage = serverErrorMessage;
        Command = command;
    }

    public ServerException(string message, string serverErrorMessage, string command, Exception innerException)
        : base(message, innerException)
    {
        ServerErrorMessage = serverErrorMessage;
        Command = command;
    }
}

/// <summary>
/// Thrown when communication with the server fails.
/// </summary>
public class ServerCommunicationException : Exception
{
    public ServerCommunicationException(string message)
        : base(message) { }

    public ServerCommunicationException(string message, Exception innerException)
        : base(message, innerException) { }
}

/// <summary>
/// Thrown when server response cannot be deserialized.
/// </summary>
public class ServerResponseParsingException : Exception
{
    public string RawResponse { get; }

    public ServerResponseParsingException(string message, string rawResponse)
        : base(message)
    {
        RawResponse = rawResponse;
    }

    public ServerResponseParsingException(string message, string rawResponse, Exception innerException)
        : base(message, innerException)
    {
        RawResponse = rawResponse;
    }
}

/// <summary>
/// Thrown when input validation fails.
/// </summary>
public class ValidationException : Exception
{
    public string ParameterName { get; }

    public ValidationException(string message, string parameterName)
        : base(message)
    {
        ParameterName = parameterName;
    }
}
