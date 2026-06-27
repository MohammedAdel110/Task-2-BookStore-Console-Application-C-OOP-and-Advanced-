namespace BookStoreApp.Domain;

public class PaperbackBook : Book
{
    public override string FormatName => "Paperback";
}

public class EBook : Book
{
    public override string FormatName => "E-Book";
}

public class AudioBook : Book
{
    public override string FormatName => "Audiobook";
}
