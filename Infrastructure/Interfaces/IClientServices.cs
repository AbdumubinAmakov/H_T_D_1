using System;
using Domain.Entitie;

namespace Infrastructure.Interfaces;

public interface IClientServices
{
     List<Client> Getall();
    Client? GetById(int id);
    int Create(Client client);
    int Update(Client client);
    int Delete(int id);
}
