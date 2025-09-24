namespace SmartCanteen.Models
{
    public class Payment
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; }

        // Khóa ngoại
        public int OrderId { get; set; }
        public Order? Order { get; set; }


    }
}
