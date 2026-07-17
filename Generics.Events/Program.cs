namespace Generics.Events;

class Program
{
    private static void Main()
    {
        PrintTitle("Generic Events");

        PureGenericDelegateEventDemo();
        EventHandlerGenericEventDemo();
        EventBusDemo();
        RealLifeAnalogyDemo();
    }

    private static void PureGenericDelegateEventDemo()
    {
        PrintSection("Pure custom generic delegate events");

        var intNotifier = new GenericNotifier<int>();
        intNotifier.Notified += value => Console.WriteLine($"[custom<int>] {value}");
        intNotifier.Publish(10);
        intNotifier.Publish(42);

        var textNotifier = new GenericNotifier<string>();
        textNotifier.Notified += value => Console.WriteLine($"[custom<string>] {value}");
        textNotifier.Publish("hello");
        textNotifier.Publish("custom delegate event");
    }

    private static void EventHandlerGenericEventDemo()
    {
        PrintSection("Basic generic event with EventArgs<T>");

        var intPublisher = new ValuePublisher<int>();
        intPublisher.ValueChanged += OnIntChanged;
        intPublisher.Publish(10);
        intPublisher.Publish(42);
        intPublisher.ValueChanged -= OnIntChanged;

        var textPublisher = new ValuePublisher<string>();
        textPublisher.ValueChanged += (sender, args) =>
            Console.WriteLine($"[string event] New text value: {args.Value}");
        textPublisher.Publish("hello");
        textPublisher.Publish("generic events");
    }

    private static void EventBusDemo()
    {
        PrintSection("Generic event bus pattern");

        var bus = new EventBus();

        bus.Subscribe<OrderPlaced>(e =>
            Console.WriteLine($"Order placed: #{e.OrderId}, amount={e.TotalAmount}"));

        bus.Subscribe<InventoryLow>(e =>
            Console.WriteLine($"Inventory low: {e.Sku}, remaining={e.Remaining}"));

        bus.Publish(new OrderPlaced(1001, 249.99m));
        bus.Publish(new InventoryLow("KB-01", 3));

        bus.Subscribe<OrderPlaced>(_ => throw new InvalidOperationException("Demo handler failure"));

        List<Exception> errors = bus.PublishSafe(new OrderPlaced(1002, 15.5m));
        Console.WriteLine($"PublishSafe errors captured: {errors.Count}");
        foreach (Exception ex in errors)
        {
            Console.WriteLine($"  - {ex.Message}");
        }
    }

    private static void RealLifeAnalogyDemo()
    {
        PrintSection("Real-life analogy: smart home notifications");

        var tempSensor = new ValuePublisher<double>();
        var doorSensor = new ValuePublisher<string>();

        tempSensor.ValueChanged += (s, e) =>
        {
            if (e.Value > 28.0)
            {
                Console.WriteLine($"[AC] Turn on cooling, temperature={e.Value}");
            }
        };

        doorSensor.ValueChanged += (s, e) =>
            Console.WriteLine($"[Security] Door status changed: {e.Value}");

        tempSensor.Publish(26.5);
        tempSensor.Publish(29.3);
        doorSensor.Publish("Front door opened");
    }

    private static void OnIntChanged(object? sender, ValueChangedEventArgs<int> args)
    {
        Console.WriteLine($"[int event] New int value: {args.Value}");
    }

    private static void PrintTitle(string text)
    {
        Console.WriteLine();
        Console.WriteLine(new string('=', 60));
        Console.WriteLine(text);
        Console.WriteLine(new string('=', 60));
    }

    private static void PrintSection(string text)
    {
        Console.WriteLine();
        Console.WriteLine($"-- {text}");
    }
}

internal sealed class ValueChangedEventArgs<T> : EventArgs
{
    public ValueChangedEventArgs(T value)
    {
        Value = value;
    }

    public T Value { get; }
}

internal delegate void GenericNotificationHandler<T>(T value);

internal sealed class GenericNotifier<T>
{
    public event GenericNotificationHandler<T>? Notified;

    public void Publish(T value)
    {
        Notified?.Invoke(value);
    }
}

internal sealed class ValuePublisher<T>
{
    public event EventHandler<ValueChangedEventArgs<T>>? ValueChanged;

    public void Publish(T value)
    {
        ValueChanged?.Invoke(this, new ValueChangedEventArgs<T>(value));
    }
}

internal interface IEvent
{
}

internal sealed class OrderPlaced : IEvent
{
    public OrderPlaced(int orderId, decimal totalAmount)
    {
        OrderId = orderId;
        TotalAmount = totalAmount;
    }

    public int OrderId { get; }
    public decimal TotalAmount { get; }
}

internal sealed class InventoryLow : IEvent
{
    public InventoryLow(string sku, int remaining)
    {
        Sku = sku;
        Remaining = remaining;
    }

    public string Sku { get; }
    public int Remaining { get; }
}

internal sealed class EventBus
{
    private readonly Dictionary<Type, List<Delegate>> _handlers = new();

    public void Subscribe<TEvent>(Action<TEvent> handler) where TEvent : IEvent
    {
        Type key = typeof(TEvent);
        if (!_handlers.TryGetValue(key, out List<Delegate>? list))
        {
            list = new List<Delegate>();
            _handlers[key] = list;
        }

        list.Add(handler);
    }

    public void Publish<TEvent>(TEvent evt) where TEvent : IEvent
    {
        Type key = typeof(TEvent);
        if (!_handlers.TryGetValue(key, out List<Delegate>? list))
        {
            return;
        }

        foreach (Delegate del in list)
        {
            ((Action<TEvent>)del)(evt);
        }
    }

    public List<Exception> PublishSafe<TEvent>(TEvent evt) where TEvent : IEvent
    {
        Type key = typeof(TEvent);
        var errors = new List<Exception>();

        if (!_handlers.TryGetValue(key, out List<Delegate>? list))
        {
            return errors;
        }

        foreach (Delegate del in list)
        {
            try
            {
                ((Action<TEvent>)del)(evt);
            }
            catch (Exception ex)
            {
                errors.Add(ex);
            }
        }

        return errors;
    }
}