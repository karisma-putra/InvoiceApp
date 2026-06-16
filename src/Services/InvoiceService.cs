using InvoiceApp.Models;

namespace InvoiceApp.Services
{
    public class InvoiceService
    {
        // Teknik 1: Table-driven construction (pajak)
        private readonly Dictionary<string, double> _taxRates = new()
        {
            { "Standard", 0.10 },
            { "Premium", 0.15 },
            { "Exempt", 0.0 }
        };
        
        public double CalculateSubtotal(Invoice invoice)
        {
            return invoice.Items.Sum(item => item.GetTotal());
        }
        
        public double CalculateTax(Invoice invoice, string taxType)
        {
            if (!_taxRates.ContainsKey(taxType))
                throw new ArgumentException($"Tipe pajak {taxType} tidak ditemukan");
            
            var subtotal = CalculateSubtotal(invoice);
            return subtotal * _taxRates[taxType];
        }
        
        public double CalculateTotal(Invoice invoice, string taxType)
        {
            var subtotal = CalculateSubtotal(invoice);
            var tax = CalculateTax(invoice, taxType);
            return subtotal + tax;
        }
    }
}