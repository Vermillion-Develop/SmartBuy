using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using SmartBuy.Services.Interfaces;
using SmartBuyShared.Models;
using SmartBuyShared.RequestsDTO;

namespace SmartBuy.Services.Api;

public class UserApi : IUserApi
{
    private HttpClient _httpClient;
    public UserApi()
    {
        _httpClient = new HttpClient { BaseAddress = new Uri("http://100.65.4.111:5000") };
    }

    public async Task<ApiResult<UserDTO>?> LoginInAsync(string login, string password)
    {
        try
        {
            RequestLoginDTO request = new RequestLoginDTO(){Login = login, Password = password};
            var response = await _httpClient.PostAsJsonAsync("api/User/getLogined", request);
            int statusCode = (int)response.StatusCode;

            if (response.IsSuccessStatusCode)
            {
                var user = await response.Content.ReadFromJsonAsync<UserDTO>();
                if(user != null)
                {
                    return ApiResult<UserDTO>.Ok(user, statusCode);
                }
                return ApiResult<UserDTO>.Fail("Сервер прислал пустой ответ", statusCode);
            }
            var errorText = await response.Content.ReadAsStringAsync();
            return ApiResult<UserDTO>.Fail(string.IsNullOrWhiteSpace(errorText) ? $"Ошибка сервера: {response.StatusCode}" : errorText, statusCode);
        }

        catch (Exception  ex)
        {
            return ApiResult<UserDTO>.Fail($"Ошибка на сервере: {ex.Message}");
        }
    }

    public async Task<ApiResult<bool>> RegisterAsync()
    {
        try
        {
            RequestSignUpDTO request = new(){};
        }
        catch (Exception ex)
        {
            
        }
    }
}
