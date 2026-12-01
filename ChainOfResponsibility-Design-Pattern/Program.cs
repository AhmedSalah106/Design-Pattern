



using ChainOfResponsibility_Design_Pattern;
using ChainOfResponsibility_Design_Pattern.Handler;

ProductValidationHandler productValidationHandler = new ProductValidationHandler();
PaymentHandler paymentHandler = new PaymentHandler();
ShippingHandler shippingHandler = new ShippingHandler();
StockHandler stockHandler = new StockHandler();

productValidationHandler.SetNext(paymentHandler);
stockHandler.SetNext(shippingHandler);
paymentHandler.SetNext(stockHandler);

Order order = new Order
{
    OrderId = 1,
    Quantity = 2,
    Price = 100.0m
};

bool result = productValidationHandler.Handle(order);

Console.WriteLine(result);