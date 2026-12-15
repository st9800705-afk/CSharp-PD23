using System.Text;
using Lab4;

Console.OutputEncoding = Encoding.UTF8;
var library = new Library();
library.AddBook(new Book(1, "Тигролови", "Іван Багряний"));
library.AddBook(new Book(2, "Місто", "Валер’ян Підмогильний"));
library.AddBook(new Book(3, "Захар Беркут", "Іван Франко"));
library.AddReader(1, "Артем");
library.AddReader(2, "Олена");

library.ShowBooks();
library.ShowBooks(available: true);
library.Lend(1, 1);
library.Lend(1, 2);
library.Lend(2, 1);
library.ShowReaders();
library.ShowBooks(available: false);
library.Return(1, 2);
library.Return(1, 1);
library.ShowBooks(available: true);
library.Lend(1, 2);
library.ShowReaders();
library.Lend(99, 1);
library.Lend(3, 99);
