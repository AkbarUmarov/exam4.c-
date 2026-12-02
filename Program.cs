//Task1

//Интерфейс як намуди классе мебошад ки бо он шартнома мебандад, 
//яъне дар он танхо методхо сохта мешавад. ва дар дочерный класс он методхо истифода бурда мешавад.

//Фаркияти Интерфейс аз Абстракт
//дар Абрстракт поля сохта метавонем ва методхои бе ягон шарт сохта метавонем.
//дар Интерфейс поля сохта наметавонем ва дар он ба методхо ягон шарт монде намтавонем.

//Task 2
//Static Class-Ин як намуди классе мебошад ки барои халли масалахои математики истифода мебарам.

//Task 3
//Generis -  динамическый массиве мебошад, ки барои 
//1.Гурухи  якум кухнатраин ки любой намуди элементро  кабул мекунад масалан : ArrayList;
//2. Гурухи дуюм бошад дар аввал мо типи элементро медихем ва он факат як намудро кабул мекунад масалан : List;


//Task4
//Enum - ин як намуди классе мебошад ки дар он факат элементхоро менависем ки дар вакти код навистан номи элементро хато менависем.


//Task 6

Library library = new Library();
Book book1 = new Book
{
    Id = 1,
    Title = "Shohnoma",
    Author = "Firdavsi"
};
Book book2 = new Book
{
    Id = 2,
    Title = "Maktabi kuhna",
    Author = "Ayni"
};
Book book3 = new Book
{
    Id = 3,
    Title = "Duvozdah Darvozai Buxoro",
    Author = "Ayni"
};
library.AddBook(book1);
library.AddBook(book2);
library.AddBook(book3);

library.DisplayBooks();
library.DeleteBook(book2);
var n = library.SearchByAuthor("Ayni");
System.Console.WriteLine(n);
var n2 = library.SearchByTitle("Maktabi kuhna");
System.Console.WriteLine(n2);
library.DisplayBooks();










