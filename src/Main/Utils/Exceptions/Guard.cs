using SDL3;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text.Json;

namespace Monod.Utils.Exceptions;

/// <summary>
/// Class for methods that only throw exception, for performance.
/// </summary>
public static class Guard
{
    /// <summary>
    /// Throw a new <see cref="System.Collections.Generic.KeyNotFoundException"/>.
    /// </summary>
    /// <param name="key">Key that was not found in a given array/dictionary/etc.</param>
    [DoesNotReturn]
    public static void KeyNotFoundException(object key) => throw new KeyNotFoundException($"Key not found: '{key}'");

    /// <summary>
    /// Throw a new <see cref="ArgumentException"/> with message: "Key already exists: '{key}'".
    /// </summary>
    /// <param name="key">Key that already exists in a given array/dictionary/etc.</param>
    [DoesNotReturn]
    public static void DuplicateKeyException(object key) => throw new ArgumentException($"Key already exists: '{key}'.");

    /// <summary>
    /// Throw a new <see cref="System.InvalidOperationException"/> with the given <paramref name="message"/>.
    /// </summary>
    /// <param name="message">Message that is passed to <see cref="System.InvalidOperationException"/>.</param>
    [DoesNotReturn]
    public static void InvalidOperationException(string message) => throw new InvalidOperationException(message);

    [DoesNotReturn]
    public static void ArgumentException(string message) => throw new ArgumentException(message);

    [DoesNotReturn]
    public static void ArgumentException(string message, string paramName) => throw new ArgumentException(message, paramName);

    [DoesNotReturn]
    public static void Exception(string message) => throw new Exception(message);

    public static void InvalidEnumValue<TEnum>(TEnum value, [CallerArgumentExpression(nameof(value))] string? caller = null) => throw new InvalidEnumValueException<TEnum>(value, caller);
    public static void InvalidEnumValue<TEnum>(string message, TEnum value) => throw new InvalidEnumValueException<TEnum>(message, value);

    [DoesNotReturn]
    public static void JsonException(string message) => throw new JsonException(message);

    //todo: new exception type for sdl errors?
    [DoesNotReturn]
    public static void SDLError() => throw new Exception("SDL: " + SDL.GetError());
    public static T SDLError<T>() => throw new Exception("SDL: " + SDL.GetError());
    [DoesNotReturn]
    public static void SDLErrorIfNull(object? value)
    {
        if (value is null)
            throw new Exception("SDL: " + SDL.GetError());
    }
    [DoesNotReturn]
    public static void SDLErrorIfStructNull<T>(T? value)
    {
        if (value is null)
            throw new Exception("SDL: " + SDL.GetError());
    }
}