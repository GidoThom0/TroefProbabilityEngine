namespace Troef.Shared;

public union Result<T>(Success<T>, Failure);

public sealed record Success<T> (T Value);

public sealed record Failure (string Message);