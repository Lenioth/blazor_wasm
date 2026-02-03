using Blazored.LocalStorage;

namespace blazor.Auth;

public class TokenStore
{
  private readonly ILocalStorageService _ls;
  private const string Key = "auth_token";

  public TokenStore(ILocalStorageService ls) => _ls = ls;

  public async Task SetTokenAsync(string token) =>
      await _ls.SetItemAsync(Key, token);

  public async Task<string?> GetTokenAsync() =>
      await _ls.GetItemAsync<string>(Key);

  public async Task RemoveTokenAsync() =>
      await _ls.RemoveItemAsync(Key);
}
