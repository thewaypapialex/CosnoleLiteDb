// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");



var db = new LiteDB.LiteDatabase(@"MyData.litedb");

var col = db.GetCollection<User>("users");

//insert demo data
var user = new User
{
    FirstName = "Mara",
    LastName = "Sir",
    Email = "Mara@gmail.com",
    Password = "Mara123"
 };

col.Insert(user);

//query demo data
var results = col.FindAll();
foreach (var item in results)
{
    Console.WriteLine($"{item.Id} {item.FirstName} {item.LastName} {item.Email} {item.Password}");
}

//update demo data
//var user = col.FindById(1);
//user.FirstName = "UpdatedName";
//col.Update(user);

//delete demo data
//col.Delete(1);
////verify delete
//var results = col.FindAll();
//foreach (var item in results)
//{
//    Console.WriteLine($"{item.Id} {item.FirstName} {item.LastName} {item.Email} {item.Password}");
//}





public class User
{
    public int Id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
}