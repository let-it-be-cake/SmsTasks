using SmsTask.Exceptions;
using SmsTask.Models;
using SmsTask.Services.Abstractions;
using System;
using System.Linq;

namespace SmsTask.Services.Implementations.Validator;

/// <summary>
/// Validates orders.
/// </summary>
internal class OrderValidator : IValidator<Order>
{
    public void ValidateAndThrow(Order order)
    {
        if (order == null)
        {
            throw new ArgumentNullException(nameof(order), "Order cannot be null.");
        }

        if (order.OrderId == default)
        {
            throw new ArgumentException(nameof(order.OrderId), "OrderId cannot be empty.");
        }

        if (order.MenuItems == null || !order.MenuItems.Any())
        {
            throw new ValidationException(
                "Order must contain at least one item.",
                nameof(order.MenuItems));
        }

        for (int i = 0; i < order.MenuItems.Count; i++)
        {
            var item = order.MenuItems[i];

            if (item.Id <= 0)
            {
                throw new ValidationException(
                    $"Order item at index {i} has an invalid Id: it cannot be null below zero.",
                    nameof(OrderItem.Id));
            }

            if (item.Quantity <= 0)
            {
                throw new ValidationException(
                    $"Order item '{item.Id}' has an invalid quantity: it must be greater than zero.",
                    nameof(OrderItem.Quantity));
            }
        }
    }
}
