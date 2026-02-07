public interface IPrinter

{

    void Print(string content);

}
public interface IScan

{
    void Scan(string content);

}
public interface IFax

{
    void Fax(string content);

}

public interface IAllInOnePrinter : IPrinter, IScan, IFax
{

}

public class AllInOnePrinter : IPrinter, IScan, IFax

{

    public void Print(string content)

    {

        Console.WriteLine("Printing: " + content);

    }


    public void Scan(string content)

    {

        Console.WriteLine("Scanning: " + content);

    }


    public void Fax(string content)

    {

        Console.WriteLine("Faxing: " + content);

    }

}


public class BasicPrinter : IPrinter

{

    public void Print(string content)

    {

        Console.WriteLine("Printing: " + content);

    }


    public void Scan(string content)

    {

        throw new NotImplementedException();

    }


    public void Fax(string content)

    {

        throw new NotImplementedException();
    }
}