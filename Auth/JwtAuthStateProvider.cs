using Microsoft.AspNetCore.Components.Authorization;
using System.Security.Claims;

namespace blazor.Auth;

public class JwtAuthStateProvider : AuthenticationStateProvider
{
  private readonly TokenStore _tokenStore;

  public JwtAuthStateProvider(TokenStore tokenStore) => _tokenStore = tokenStore;

  public override async Task<AuthenticationState> GetAuthenticationStateAsync()
  {
    var token = await _tokenStore.GetTokenAsync();

    if (string.IsNullOrWhiteSpace(token))
      return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));

    // simples: considera logado se tem token
    var identity = new ClaimsIdentity(new[]
    {
            new Claim(ClaimTypes.Name, "User")
        }, "jwt");

    return new AuthenticationState(new ClaimsPrincipal(identity));
  }

  public void NotifyAuthChanged() =>
      NotifyAuthenticationStateChanged(GetAuthenticationStateAsync());
}
