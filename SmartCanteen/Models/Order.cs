namespace SmartCanteen.Models
{
    public class Order
    {
        public int Id { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal Total { get; set; }

        // Quan hệ
        public ICollection<Payment>? Payments { get; set; }
    }
}
