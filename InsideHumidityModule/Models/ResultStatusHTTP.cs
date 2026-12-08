using System;
using System.Collections.Generic;
using System.Text;

namespace InsideHumidityModule.Models;

public enum ResultStatusHTTP
{
    Found = 200,
    Created = 201,
    Invalid = 400,
    Not_Found = 404,
    Already_Exist = 409,
    Failed = 500,
}
