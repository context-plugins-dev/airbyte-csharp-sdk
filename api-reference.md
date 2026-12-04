# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and where an operation offers an `…AsResult` sibling, that sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AirbyteClient](src/Airbyte/AirbyteClient.cs)

## WellKnown

> Source: [WellKnown](src/Airbyte/Api/WellKnown.cs)

<details>
<summary><code>Task GetApiCatalog(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.WellKnown.GetApiCatalog();
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/Airbyte/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Airbyte/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## AirbyteMarketingSite

> Source: [AirbyteMarketingSite](src/Airbyte/Api/AirbyteMarketingSite.cs)

<details>
<summary><code>Task GetHomepage(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AirbyteMarketingSite.GetHomepage();
}
catch (ApiException<RawError> ex)
{
    // TODO: Handle 'ex.Error' of type RawError
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/Airbyte/Core/Exceptions/ApiException.cs)&lt;[RawError](src/Airbyte/Core/ErrorResponse/RawError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## X402

> Source: [X402](src/Airbyte/Api/X402.cs)

<details>
<summary><code>Task X402DiscoveryProbe(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Returns HTTP 402 with PAYMENT-REQUIRED for agent scanners. No charge on the marketing origin.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.X402.X402DiscoveryProbe();
}
catch (ApiException<X402DiscoveryProbeError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/Airbyte/Core/Exceptions/ApiException.cs)&lt;[X402DiscoveryProbeError](src/Airbyte/Errors/X402DiscoveryProbeError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

