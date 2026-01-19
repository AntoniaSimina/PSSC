using domain.models;

namespace domain.operations;

public class GenerateOperation : ShippingOperation
{
    public GeneratedAWB CreateAWB(PendingAWB pendingAWB)
    {
        string? orderIdString = pendingAWB.order.OrderId!.ToString();

        if ((orderIdString == null) || (orderIdString.Length >= AWB_LENGTH))
        {
            throw new ArgumentException("OrderId length is too long");
        }

        Random randomNumberGenerator = new Random();
        char[] awbValue = new char[AWB_LENGTH];
        int orderIdLength = orderIdString.Length;

        for (int i = FIRST_INDEX; i < orderIdLength; i++)
        {
            awbValue[i] = orderIdString[i];
        }
        for (int i = orderIdLength; i < AWB_LENGTH; i++)
        {
            awbValue[i] = DIGITS[randomNumberGenerator.Next(DIGITS.Length)];
        }

        return new GeneratedAWB(DateTime.Now,
            pendingAWB.order.OrderId!.Value,
            new string(awbValue)
        );
    }

    private const int AWB_LENGTH = 11;
    private const int FIRST_INDEX = 0;
    private const string DIGITS = "0123456789";
}