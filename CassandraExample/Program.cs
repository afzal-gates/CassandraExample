using Cassandra;

namespace CassandraExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var cluster = Cluster.Builder().AddContactPoints("127.0.0.1").WithCredentials("username", "password").Build();
            var session = cluster.Connect("cv");
            string statment = @"CREATE TABLE IF NOT EXISTS users (
                     user_id uuid,
                     first_name text,
                     last_name text,
                     email text,
                     attributes map<text, text>,
                     PRIMARY KEY (user_id)
                    );";

            var insert = session
               .Execute(statment);

            var userId = Guid.NewGuid();

            var query = @"CREATE TYPE IF NOT EXISTS detailtype (
                col1 TEXT,
                col2 TEXT
            );";

            var result = session.Execute(query);

            query = @"DROP TABLE IF EXISTS details;";
            result = session.Execute(query);

            query = @"CREATE TABLE IF NOT EXISTS details(
               key uuid,
               detail map<text, text>,
               PRIMARY KEY(KEY)
            ); ";
            result = session.Execute(query);


            var dddss = session.Execute($"INSERT INTO details (key) VALUES ({userId});");


            for (int i = 0; i < 10; i++)
            {
                //string query1 = @"UPDATE details SET detail += {'home': 'Tucson'} WHERE key =" + userId.ToString();
                string query1 = @"UPDATE details SET detail += {'7712 E. Broadway-" + Guid.NewGuid().ToString() + "':'Tucson-" + Guid.NewGuid().ToString() + "'} WHERE key =" + userId.ToString();

                var fff = session.Execute(query1);
            }



            query = @"SELECT detail FROM details;";
            result = session.Execute(query);
           
            //var dddss = session.Execute($"INSERT INTO users (user_id, first_name, last_name,email) VALUES ({userId}, 'Afzal', 'Hossain', 'afzal.dpi07@gmail.com')");

            //for (int i = 0; i < 5; i++)
            //{
            //    string query1 = $"UPDATE users SET attributes += {{'{"Att-" + i.ToString()}': '{i.ToString()}'}} WHERE user_id ={userId}";

            //    var fff = session.Execute(query1);
            //}

            //var query = "SELECT keys(attributes), values(attributes) FROM users";
            //var result = session.Execute(query);
            //foreach (var row in result)
            //{
            //    var keys = row.GetValue<ICollection<string>>(0);
            //    var values = row.GetValue<ICollection<string>>(1);
            //    foreach (var key in keys)
            //    {
            //        var ddd = keys.ToList().IndexOf(key);
            //        //var value = values[ddd];
            //        //Console.WriteLine($"Attribute: {key} Value: {value}");
            //    }
            //}
            session.Dispose();
            cluster.Dispose();
        }
    }
}