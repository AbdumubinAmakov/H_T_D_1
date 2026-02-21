using System;
using Domain.Entitie;
using Infrastructure.Interfaces;
using Npgsql;


namespace Infrastructure.Services;

public class ClientServices : IClientServices
{
    private const string connectionString=@"Host=localhost;
                                            Port=5432;
                                            Username=postgres;
                                            Database=BankAccaunt;
                                            Password=12345";
    public int Create(Client client)
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();

        var cmd = @$"insert into clients(fullname, birthdate, email, phone, balance)
                    values ('{client.FullName}', '{client.BirthDate}', '{client.Email}', 
                    '{client.Phone}', {client.Balance})";

        var command = new NpgsqlCommand(cmd, connection);
        int result = command.ExecuteNonQuery();

        return result;
    }

    public int Delete(int id)
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();

        var cmd = @$"delete from clients where id = {id}";

        var command = new NpgsqlCommand(cmd, connection);
        int result = command.ExecuteNonQuery();

        return result;
    }

    public List<Client> GetAll()
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();

        var cmd = @$"select * from clients";
        var command = new NpgsqlCommand(cmd, connection);

        var clients = new List<Client>();

        var reader = command.ExecuteReader();
        while (reader.Read())
        {
            clients.Add(new Client
            {
                Id = reader.GetInt32(0),
                FullName = reader.GetString(1),
                BirthDate = reader.GetDateTime(2),
                Email = reader.GetString(3),
                Phone = reader.GetString(4),
                Balance = reader.GetDecimal(5)
            });
        }

        return clients;
    }

    public List<Client> Getall()
    {
        throw new NotImplementedException();
    }

    public Client? GetById(int id)
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();

        var cmd = @$"select * from clients where id = {id}";
        var command = new NpgsqlCommand(cmd, connection);

        var reader = command.ExecuteReader();
        reader.Read();
        
        return new Client
        {
            Id = reader.GetInt32(0),
            FullName = reader.GetString(1),
            BirthDate = reader.GetDateTime(2),
            Email = reader.GetString(3),
            Phone = reader.GetString(4),
            Balance = reader.GetDecimal(5)
        };;
    }

    public int Update(Client client)
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();

        var cmd = @$"update clients set 
                    fullname = '{client.FullName}', 
                    birthdate = '{client.BirthDate}', 
                    email = '{client.Email}', 
                    phone = '{client.Phone}', 
                    balance = {client.Balance}
                    where id = {client.Id}";

        var command = new NpgsqlCommand(cmd, connection);
        int result = command.ExecuteNonQuery();

        return result;
    }
}
