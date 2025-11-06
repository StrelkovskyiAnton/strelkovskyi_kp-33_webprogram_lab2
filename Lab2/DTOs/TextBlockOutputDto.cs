namespace Lab2.DTOs
{
    public class TextBlockOutputDto
    {
        public int Id { get; set; }
        public string Text { get; set; }
        public float? XCoordinate { get; set; }
        public float? YCoordinate { get; set; }
        public float FontSize { get; set; }
        public string Style { get; set; } = "";
    }
}
