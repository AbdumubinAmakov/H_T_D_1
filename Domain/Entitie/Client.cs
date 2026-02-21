using System;

namespace Domain.Entitie;

public class Client
{
    public int Id {get;set;}
    public string FullName{get;set;}=string.Empty;
    public DateTime BirthDate{get;set;}
    public string Email{get;set;}=string.Empty;
    public string Phone{get;set;}=string.Empty;
    public string Address{get;set;}=string.Empty;
    public string AccauntNumber{get;set;}=string.Empty;
    public string AccauntType{get;set;}=string.Empty;
    public decimal Balance {get;set;}
    public string Branch{get;set;}=string.Empty;
    public DateTime CreatedAt{get;set;}
    public DateTime UpdatedAt{get;set;}
}
