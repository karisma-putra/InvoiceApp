using InvoiceApp.Models;
using InvoiceApp.Services;

var service = new InvoiceService();

Console.WriteLine("=== INVOICE SYSTEM ===\n");

// Input Invoice ID
Console.Write("Masukkan Invoice ID: ");
var invoiceId = Console.ReadLine();

var invoice = new Invoice(invoiceId, DateTime.Now);

// Input Items
Console.WriteLine("\nMasukkan items (ketik 'done' untuk selesai):");
while (true)
{
    Console.Write("Deskripsi (atau 'done'): ");
    var desc = Console.ReadLine();
    
    if (desc.ToLower() == "done") break;
    
    Console.Write("Quantity: ");
    int qty = int.Parse(Console.ReadLine());
    
    Console.Write("Unit Price: ");
    double price = double.Parse(Console.ReadLine());
    
    invoice.Items.Add(new InvoiceItem(desc, qty, price));
}

// Pilih tipe pajak
Console.WriteLine("\nTipe Pajak: Standard (10%), Premium (15%), Exempt (0%)");
Console.Write("Pilih tipe: ");
var taxType = Console.ReadLine();

// Hitung & Tampilkan
var subtotal = service.CalculateSubtotal(invoice);
var tax = service.CalculateTax(invoice, taxType);
var total = service.CalculateTotal(invoice, taxType);

Console.WriteLine("\n=== INVOICE RESULT ===");
Console.WriteLine($"Invoice ID: {invoice.InvoiceId}");
Console.WriteLine($"Tanggal: {invoice.InvoiceDate:dd-MM-yyyy}");
Console.WriteLine($"\nDetail Items:");
foreach (var item in invoice.Items)
{
    Console.WriteLine($"  {item.Description}: {item.Quantity} x Rp {item.UnitPrice:N0} = Rp {item.GetTotal():N0}");
}
Console.WriteLine($"\nSubtotal: Rp {subtotal:N0}");
Console.WriteLine($"Pajak ({taxType}): Rp {tax:N0}");
Console.WriteLine($"TOTAL: Rp {total:N0}");

// Export ke file
Console.Write("\nExport ke file? (y/n): ");
if (Console.ReadLine().ToLower() == "y")
{
    var filename = $"invoice_{invoice.InvoiceId}_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
    File.WriteAllText(filename, $@"=== INVOICE ===
ID: {invoice.InvoiceId}
Tanggal: {invoice.InvoiceDate:dd-MM-yyyy}

Items:
{string.Join("\n", invoice.Items.Select(i => $"  {i.Description}: {i.Quantity} x Rp {i.UnitPrice:N0}"))}

Subtotal: Rp {subtotal:N0}
Pajak: Rp {tax:N0}
TOTAL: Rp {total:N0}");
    
    Console.WriteLine($"✓ Tersimpan: {filename}");
}