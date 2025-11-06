using System.ComponentModel.DataAnnotations;

namespace Lab2.Models
{
    public class TextBlock
    {
        public int Id { get; set; }
        public string Text { get; set; }
        public float? XCoordinate { get; set; }
        public float? YCoordinate { get; set; }
        public float FontSize { get; set; }
        public string Style { get; set; } = "";
    }
}
