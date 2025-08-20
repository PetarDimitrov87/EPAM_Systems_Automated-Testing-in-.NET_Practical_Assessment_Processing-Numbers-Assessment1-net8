namespace ProcessingNumbersAssessment1;

public static class ProcessingNumbers
{
    public static int DistanceBetweenFirstAndLastPosition(int number, int digit)
    {
        string numberAsString = number.ToString();
        int firstIndex = numberAsString.IndexOf(digit.ToString());
        int lastIndex = numberAsString.LastIndexOf(digit.ToString());

        if (firstIndex == -1)
        {
            return -1;
        }

        return lastIndex - firstIndex;
    }

    public static int CountOccurrenceOf11InBinaryNumberRepresentaion(uint number)
    {
        if (number <= 0)
        {
            return 0;
        }

        string binaryNumberAsString = Convert.ToString(number, 2);
        int count = 0;

        for (int i = 0; i < binaryNumberAsString.Length - 1; i++)
        {
            if (binaryNumberAsString[i] == '1' && binaryNumberAsString[i + 1] == '1')
            {
                count++;
            }
        }
        return count;
    }
}