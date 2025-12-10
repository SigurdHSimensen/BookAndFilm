using BookAndFilm;


bool shouldrun = true;

List<Book> books = new List<Book>();
List<Film> films = new List<Film>();

while (shouldrun)
{
    Console.WriteLine("velkommen til bok og film bibliotek.");
    Console.WriteLine("velg et alternativ:");
    Console.WriteLine("1. Legg til bok");
    Console.WriteLine("2. Legg til film");
    Console.WriteLine("3. Vis alle bøker");
    Console.WriteLine("4. Vis alle filmer");
    Console.WriteLine("5, avslutt programm");

    int input = int.Parse(Console.ReadLine());

    switch (input)
    {
        case 1:
            AddBook();
            break;
        case 2:
            AddFilm();
            break;
        case 3:
            ShowBooks();
            break;
        case 4:
            ShowFilms();
            break;
        case 5:
            shouldrun = false;
            break;

    }

}

void AddBook()
{
    Console.WriteLine("skriv inn tittel på boken");
    string titleinput = Console.ReadLine();

    Console.WriteLine("skriv inn hvor mange sider på boken");
    int pagenumberinput = int.Parse(Console.ReadLine());

    Console.WriteLine("skriv inn en beskrivelse på boken");
    string descriptioninput = Console.ReadLine();

    Console.WriteLine("skriv inn utgivelses dato på boken");
    string dateinput = Console.ReadLine();

    Book newbook = new Book(titleinput, pagenumberinput, descriptioninput, dateinput);
    books.Add(newbook);
    Console.WriteLine($" du la til boken med tittel;{newbook.Title}, den har {newbook.NumberOfPages} sider, publisert {newbook.PublicationDate}, beskrivelse; {newbook.Description}");
}

void AddFilm()
{
    Console.WriteLine("skriv inn tittel på filmen");
    string titleinput = Console.ReadLine();

    Console.WriteLine("skriv inn beskrivelse på filmen");
    string descriptioninput = Console.ReadLine();

    Console.WriteLine("skriv inn utgivelsesdato");
    DateTime dateinput = DateTime.Parse(Console.ReadLine());

    Console.WriteLine("skriv inn lengden på film i minutter");
    int lengthinput = int.Parse(Console.ReadLine());

    Film newFilm = new Film(titleinput, descriptioninput, dateinput, lengthinput);
    films.Add(newFilm);
    Console.WriteLine($" du la til filmen med tittel;{newFilm.Title}, film beskrivelse {newFilm.Description} filmen er {newFilm.LengthInMinutes} minutter lang, utgitt; {newFilm.ReleaseDate}");


}

void ShowBooks()
{
    foreach (var book in books)
    {
        Console.WriteLine($"tittel:{book.Title}, sider; {book.NumberOfPages}, publisert; {book.PublicationDate}, beskrivelse; {book.Description}");
    }
}
void ShowFilms()
{
    foreach (var film in films)
    {
        Console.WriteLine($"tittel: {film.Title}, beskrivelse {film.Description}, lengde i minutter: {film.LengthInMinutes}, utgitt: {film.ReleaseDate}");
    }
}