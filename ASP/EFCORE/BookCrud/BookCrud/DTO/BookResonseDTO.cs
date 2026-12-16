namespace BookCrud.DTO
{
    internal class BookResonseDTO
    {
        public string title;
        public string description;
        public string author;
        public double Price;
 

        public BookResonseDTO(string title, string description, string author ,double Price)
        {
            this.title = title;
            this.description = description;
            this.author = author;
            this.Price = Price;

        }
    }
}