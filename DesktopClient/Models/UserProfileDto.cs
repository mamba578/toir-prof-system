using System;

namespace DesktopClient.Models;

public class UserProfileDto
{
    public int Id {get; set;}
    public string Surname {get; set;} = string.Empty;
    public string Name {get; set; } = string.Empty;
    public string? Patronymic {get; set;}
    public string? Email {get; set;}
    public string? Phone {get; set;}
    public string? Post {get; set;}
    public string Role {get; set;} = string.Empty;
    public int? IdWork {get; set;}
    public string? WorkShopTitle {get; set;}
    public int? IdBrigade {get;set;}
    public string? BrigadeTitle {get; set;}
}
