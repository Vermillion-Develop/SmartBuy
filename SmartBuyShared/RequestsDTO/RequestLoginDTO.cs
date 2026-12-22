using System;

namespace SmartBuyShared.RequestsDTO;

public class RequestLoginDTO
{
    required public string Login { get; set; }
    required public string Password { get; set; }
}
