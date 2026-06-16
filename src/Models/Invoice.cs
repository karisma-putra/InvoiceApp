namespace InvoiceApp.Models
{
    public class Invoice
    {
        public string InvoiceId { get; set; }
        public DateTime InvoiceDate { get; set; }
        public List<InvoiceItem> Items { get; set; } = new();
        public double TaxRate { get; set; } = 0.1; // 10% pajak
        
        // Validasi menggunakan Defensive Programming
        public Invoice(string invoiceId, DateTime invoiceDate)
        {
            if (string.IsNullOrEmpty(invoiceId))
                throw new ArgumentException("Invoice ID tidak boleh kosong");
            
            if (invoiceDate > DateTime.Now)
                throw new ArgumentException("Tanggal tidak boleh di masa depan");
            
            InvoiceId = invoiceId;
            InvoiceDate = invoiceDate;
        }
    }
    
    public class InvoiceItem
    {
        public string Description { get; set; }
        public int Quantity { get; set; }
        public double UnitPrice { get; set; }
        
        public InvoiceItem(string description, int quantity, double unitPrice)
        {
            if (quantity <= 0) throw new ArgumentException("Quantity harus > 0");
            if (unitPrice < 0) throw new ArgumentException("Unit price tidak boleh negatif");
            
            Description = description;
            Quantity = quantity;
            UnitPrice = unitPrice;
        }
        
        public double GetTotal() => Quantity * UnitPrice;
    }
}