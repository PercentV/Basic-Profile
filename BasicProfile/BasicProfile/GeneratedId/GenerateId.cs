using BasicProfile.Context;
using BasicProfile.Interface;
using System;
using System.Collections.Generic;
using System.Text;

namespace BasicProfile.GeneratedId
{
    public class GenerateId : DbContext, IRetrieveId
    {
        private string? generatedId;

        public async Task<string?> GetId()
        {
            int generateId = 0;
            var read = await ReadData("SELECT PersonId FROM Person ORDER BY PersonId");

            while (read.Read())
                generateId = Convert.ToInt16(read["PersonId"]);

            generateId++;
            read.Close();

            return generatedId = generateId.ToString("0000");
        }
    }
}
