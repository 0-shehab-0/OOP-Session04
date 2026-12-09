#region Quistion 1
//a) What is Abstraction in Object-Oriented Programming? 

//  هي انك بتستخدم الحاجة من غير ما تحتاج تعرف هي بتشتغل إزاي من الداخل 

//b)  Why is abstraction considered one of the four pillars of OOP?

//1. Reduces Complexity: يقلل تعقيد الكود عن طريق إخفاء التفاصيل غير الضرورية
//2.Hides Implementation Details: يخفي طريقة تنفيذ العمليات الداخلية
//3. Improves Code Maintainability: يجعل الكود أسهل في التعديل والصيانة
//4. Improves Reusability: يساعد على إعادة استخدام الكود وتنظيمه
#endregion

#region Quistion 2
// a)  What is the difference between an Abstract Class and an Interface?

//1. Abstract Class : هو Class لا يمكن إنشاء Object منه مباشرة، ويمكن أن يحتوي على
//2. Interface : هو عقدContract يحدد الوظائف التي يجب على الـ Class تنفيذها


// b)  When would you choose an Interface instead of an Abstract Class? 

//1.عندما تريد أن تجعل Classes مختلفة تنفذ نفس الوظائف.
//2. عندما تحتاج إلى تطبيق أكثر من Interface في نفس الـ Class.
//3. عندما تريد تحديد الوظائف المطلوبة بدون فرض وراثة من Class معين.
//4. عندما تريد تحقيق مرونة أكبر في تصميم البرنامج.

//c)  Can a class inherit from multiple abstract classes? Can it implement multiple interfaces? 

//-لا يمكن للـ Class أن يرث من أكثر من Abstract Class.
//- يمكن للـ Class أن يطبق أكثر من Interface في نفس الوقت.


#endregion

#region Quistion 3




public struct DeliveryAddress
{
    public string City { get; set; }
    public string Street { get; set; }
    public int BuildingNumber { get; set; }

    public DeliveryAddress(string city, string street, int buildingNumber)
    {
        City = city;
        Street = street;
        BuildingNumber = buildingNumber;
    }

    public string GetFullAddress()
    {
        return $"{BuildingNumber}, {Street}, {City}";
    }
}

public interface ITrackable
{
    string GetTrackingStatus();
}


public interface IInsurable
{
    decimal CalculateInsurance();
}


public abstract class Shipment
{
    private string trackingCode;
    private string description;
    private decimal weight;
    private decimal deliveryFee;
    private DeliveryAddress destination;

    public string TrackingCode
    {
        get { return trackingCode; }
    }

    public string Description
    {
        get { return description; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                description = value;
        }
    }

    public decimal Weight
    {
        get { return weight; }
        set
        {
            if (value > 0)
                weight = value;
        }
    }

    public decimal DeliveryFee
    {
        get { return deliveryFee; }
        private set
        {
            if (value > 0)
                deliveryFee = value;
        }
    }

    public DeliveryAddress Destination
    {
        get { return destination; }
        set { destination = value; }
    }

    // Abstract Property
    public abstract decimal EstimatedCost { get; }

    // Constructor
    public Shipment(
        string trackingCode,
        string description,
        decimal weight,
        decimal deliveryFee,
        DeliveryAddress destination)
    {
        if (string.IsNullOrWhiteSpace(trackingCode))
            throw new ArgumentException("Invalid Tracking Code");

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Invalid Description");

        if (weight <= 0)
            throw new ArgumentException("Invalid Weight");

        if (deliveryFee <= 0)
            throw new ArgumentException("Invalid Delivery Fee");

        this.trackingCode = trackingCode;
        this.description = description;
        this.weight = weight;
        this.deliveryFee = deliveryFee;
        this.destination = destination;
    }

    // Helper Method
    protected void PrintBasicInfo()
    {
        Console.WriteLine($"Tracking Code: {TrackingCode}");
        Console.WriteLine($"Description: {Description}");
        Console.WriteLine($"Weight: {Weight}");
        Console.WriteLine($"Delivery Fee: {DeliveryFee}");
        Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
        Console.WriteLine($"Estimated Cost: {EstimatedCost}");
    }

    // Abstract Method
    public abstract void PrintShipment();
}


public class StandardShipment : Shipment, ITrackable, IInsurable
{
    public StandardShipment(
        string code,
        string description,
        decimal weight,
        decimal fee,
        DeliveryAddress destination)
        : base(code, description, weight, fee, destination)
    {
    }

    public override decimal EstimatedCost
    {
        get
        {
            return DeliveryFee + (Weight * 5);
        }
    }

    public override void PrintShipment()
    {
        Console.WriteLine("\n--- Standard Shipment ---");
        PrintBasicInfo();
    }

    public string GetTrackingStatus()
    {
        return $"Shipment {TrackingCode} is Ready.";
    }

    public decimal CalculateInsurance()
    {
        return EstimatedCost * 0.05m;
    }
}


public class ExpressShipment : Shipment, ITrackable, IInsurable
{
    public decimal ExtraFee { get; set; }

    public ExpressShipment(
        string code,
        string description,
        decimal weight,
        decimal fee,
        DeliveryAddress destination,
        decimal extraFee)
        : base(code, description, weight, fee, destination)
    {
        if (extraFee < 0)
            throw new ArgumentException("Invalid Extra Fee");

        ExtraFee = extraFee;
    }

    public override decimal EstimatedCost
    {
        get
        {
            return DeliveryFee + (Weight * 5) + ExtraFee;
        }
    }

    public override void PrintShipment()
    {
        Console.WriteLine("\n--- Express Shipment ---");
        PrintBasicInfo();
        Console.WriteLine($"Extra Fee: {ExtraFee}");
    }

    public string GetTrackingStatus()
    {
        return $"Shipment {TrackingCode} is Out for Delivery.";
    }

    public decimal CalculateInsurance()
    {
        return EstimatedCost * 0.08m;
    }
}


public class InternationalShipment : Shipment, ITrackable, IInsurable
{
    public string DestinationCountry { get; set; }
    public decimal CustomsFee { get; set; }

    public InternationalShipment(
        string code,
        string description,
        decimal weight,
        decimal fee,
        DeliveryAddress destination,
        string country,
        decimal customsFee)
        : base(code, description, weight, fee, destination)
    {
        if (string.IsNullOrWhiteSpace(country))
            throw new ArgumentException("Invalid Country");

        if (customsFee < 0)
            throw new ArgumentException("Invalid Customs Fee");

        DestinationCountry = country;
        CustomsFee = customsFee;
    }

    public override decimal EstimatedCost
    {
        get
        {
            return DeliveryFee + (Weight * 5) + CustomsFee;
        }
    }

    public override void PrintShipment()
    {
        Console.WriteLine("\n--- International Shipment ---");
        PrintBasicInfo();
        Console.WriteLine($"Country: {DestinationCountry}");
        Console.WriteLine($"Customs Fee: {CustomsFee}");
    }

    public string GetTrackingStatus()
    {
        return $"Shipment {TrackingCode} has been Delivered.";
    }

    public decimal CalculateInsurance()
    {
        return EstimatedCost * 0.12m;
    }
}


public class DeliveryReport
{
    public void PrintShipment(ITrackable shipment)
    {
        Console.WriteLine(shipment.GetTrackingStatus());
    }

    public void PrintInsurance(IInsurable shipment)
    {
        Console.WriteLine(
            $"Insurance Cost: {shipment.CalculateInsurance()}"
        );
    }
}


public class DeliveryCenter
{
    private List<Shipment> shipments = new List<Shipment>();

    public void AddShipment(Shipment shipment)
    {
        shipments.Add(shipment);
    }

    public void PrintAllShipments()
    {
        foreach (Shipment shipment in shipments)
        {
            shipment.PrintShipment();
        }
    }

    public void PrintTrackingStatuses()
    {
        foreach (ITrackable shipment in shipments)
        {
            Console.WriteLine(shipment.GetTrackingStatus());
        }
    }
}





#endregion