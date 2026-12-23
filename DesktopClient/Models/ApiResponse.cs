using System;
using System.Text.Json.Serialization;

namespace DesktopClient.Models;

public class ApiResponse<T>
{
    public bool Success {get; set;  }
    public T? Data {get;set;}
    public string? Message {get; set;}

    [JsonPropertyName("error_code")]
    public string? ErrorCode {get; set;}
}
