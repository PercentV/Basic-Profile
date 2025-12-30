using BasicProfile.Context;
using BasicProfile.Entity;
using BasicProfile.Interface;
using Microsoft.Data.SqlClient;

namespace BasicProfile.Repository
{
    public class DbPerson : DbContext
    {
        public IRetrieveId? retrieveId { get; set; }

        public async Task<SqlCommand> Insert(Person p)
        {
            //return await Command("INSERT INTO Person (PersonId, FirstName, MiddleName, LastName, Age, BirthPlace, BirthDate, Address, Contact, Email, Photo) VALUES ('"+ p.PersonId +"', '"+ p.FirstName +"', '"+ p.MiddleName +"', '"+ p.LastName +"', '"+ p.Age +"', '"+ p.BirthPlace +"', '"+ p.BirthDate +"', '"+ p.Address +"', '"+ p.Contact +"', '"+ p.Email +"', '"+ p.Photo +"')");
            string query = "INSERT INTO Person (PersonId, FirstName, MiddleName, LastName, Age, BirthPlace, BirthDate, Address, Contact, Email, Photo) VALUES (@personId, @firstName, @middleName, @lastName, @age, @birthPlace, @birthDate, @address, @contact, @email, @photo)";
            var cmd = await Command(query);
            cmd.Parameters.Add(new SqlParameter("@personId", p.PersonId));
            cmd.Parameters.Add(new SqlParameter("@firstName", p.FirstName));
            cmd.Parameters.Add(new SqlParameter("@middleName", p.MiddleName));
            cmd.Parameters.Add(new SqlParameter("@lastName", p.LastName));
            cmd.Parameters.Add(new SqlParameter("@age", p.Age));
            cmd.Parameters.Add(new SqlParameter("@birthPlace", p.BirthPlace));
            cmd.Parameters.Add(new SqlParameter("@birthDate", p.BirthDate));
            cmd.Parameters.Add(new SqlParameter("@address", p.Address));
            cmd.Parameters.Add(new SqlParameter("@contact", p.Contact));
            cmd.Parameters.Add(new SqlParameter("@email", p.Email));
            cmd.Parameters.Add(new SqlParameter("@photo", p.Photo));

            cmd.ExecuteNonQuery();
            return cmd;
        }
    }
}
