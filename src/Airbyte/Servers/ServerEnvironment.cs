using System;
using System.Text.Json.Serialization;
using Airbyte.Core.Enum;

namespace Airbyte.Servers;

[JsonConverter(typeof(StringEnumConverter<ServerEnvironment>))]
public sealed class ServerEnvironment : ClosedStringEnum<ServerEnvironment>
{
    private ServerEnvironment(string value) : base(value)
    {
    }

    public static readonly ServerEnvironment Production = new("production");

    public static ServerEnvironment Default() => Production;

    internal TResult Match<TResult>(Func<TResult> onProduction) =>
        this switch
        {
            _ when this == Production => onProduction(),
            _ => throw new InvalidOperationException($"{nameof(ServerEnvironment)} holds no known value.")
        };
}
