using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using SmartBuy.Services.Interfaces;
using SmartBuyShared.Enumerations;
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

    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() }
    };

    public async Task<ApiResult<UserDTO>?> LoginInAsync(string login, string password)
    {
        try
        {
            RequestLoginDTO request = new RequestLoginDTO(){Login = login, Password = password};
            var response = await _httpClient.PostAsJsonAsync("api/User/getLogined", request);
            int statusCode = (int)response.StatusCode;

            if (response.IsSuccessStatusCode)
            {
                var user = await response.Content.ReadFromJsonAsync<UserDTO>(_jsonOptions);
                if (user != null)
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

    public async Task<ApiResult<bool>> RegisterAsync(string family, string name, string father, 
    RoleEnum selectedRole, string phone, string email, string password)
    {
        try
        {
            RequestSignUpDTO request = new(){SecondName = family, Name = name, 
            Patronymic = father, Email = email, Password = password, Phone = phone, Role = selectedRole};
            var response = await _httpClient.PostAsJsonAsync("api/User/getRegistered", request);
            int statusCode =(int)response.StatusCode;
            if (response.IsSuccessStatusCode)
            {
                return ApiResult<bool>.Ok(true, statusCode);
            }
            var errorText = await response.Content.ReadAsStringAsync();
            return ApiResult<bool>.Fail(string.IsNullOrWhiteSpace(errorText) ? $"Ошибка сервера: {response.StatusCode}" : errorText, statusCode);
        }
        catch (Exception ex)
        {
            return ApiResult<bool>.Fail($"Ошибка на сервере: {ex.Message}");
        }
    }
}
