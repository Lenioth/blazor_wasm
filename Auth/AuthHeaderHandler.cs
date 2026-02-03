using System.Net.Http.Headers;

namespace blazor.Auth;

public class AuthHeaderHandler : DelegatingHandler
{
  private readonly TokenStore _tokenStore;

  public AuthHeaderHandler(TokenStore tokenStore) => _tokenStore = tokenStore;

  protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
  {
    var token = await _tokenStore.GetTokenAsync();
    if (!string.IsNullOrWhiteSpace(token))
      request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

    return await base.SendAsync(request, cancellationToken);
  }
}
