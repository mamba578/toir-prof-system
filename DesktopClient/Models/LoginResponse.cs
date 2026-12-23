using System;
using Avalonia.Markup.Xaml.Styling;

namespace DesktopClient.Models;

public class LoginResponse
{
    public string Token {get; set;} = string.Empty;
    public int Id {get; set;} 
    public string Surname {get; set;} = string.Empty;
    public string Name {get;set;} = string.Empty;
    public string Role {get; set;} = string.Empty;
    public int? IdWork {get; set;}
}
