namespace SmsTask.gRPC.Services.Abstractions;

/// <summary>
/// Abstraction for validating orders and other input data.
/// </summary>
public interface IValidator<T>
{
    /// <summary>
    /// Validates an order.
    /// </summary>
    /// <param name="instance">The order to validate.</param>
    /// <exception cref="Exceptions.ValidationException">Thrown when validation fails.</exception>
    void ValidateAndThrow(T instance);
}
