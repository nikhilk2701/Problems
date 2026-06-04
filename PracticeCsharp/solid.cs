// class OrderService
// {
//     public void PlaceOrder()
//     {
//         SaveOrder();
//         SendEmail();
//         GenerateInvoice();
//     }
// }
class OrderRepository
{
    public void SaveOrder()
    {
        // Logic to save the order using _orderRepository
    }
}
class EmailService
{
    public void SendEmail()
    {
        // Logic to send email using _emailService
    }
}
class InvoiceService
{
    public void GenerateInvoice()
    {
        // Logic to generate invoice using _invoiceService  }
    }
}
class OrderService
{
    private readonly OrderRepository _orderRepository;
    private readonly EmailService _emailService;
    private readonly InvoiceService _invoiceService;

    public OrderService(OrderRepository orderRepository, EmailService emailService, InvoiceService invoiceService)
    {
        _orderRepository = orderRepository;
        _emailService = emailService;
        _invoiceService = invoiceService;
    }

    public void PlaceOrder()
    {
        _orderRepository.SaveOrder();
        _emailService.SendEmail();
        _invoiceService.GenerateInvoice();
    }




}