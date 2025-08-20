using NUnit.Framework;
using static ProcessingNumbersAssessment1.ProcessingNumbers;

namespace ProcessingNumbersAssessment1.Tests;

[TestFixture]
public class ProcessingNumbersTests
{
    [TestCase(75897865, 1, -1)]
    [TestCase(75897865, 7, 4)]
    [TestCase(75897865, 8, 3)]
    [TestCase(75897865, 5, 6)]
    [TestCase(75897865, 9, 0)]
    [TestCase(75897865, 6, 0)]
    [TestCase(959444679, 9, 8)]
    [TestCase(515, 5, 2)]
    [TestCase(5554555, 5, 6)]
    [TestCase(712345687, 7, 8)]
    [TestCase(12345678, 9, -1)]
    [TestCase(12345678, 0, -1)]
    public void DistanceBetweenFirstAndLastPositionCorrect(int number, int digit, int expected)
    {
        Assert.That(expected == DistanceBetweenFirstAndLastPosition(number, digit), "distance between digit is not correct");
    }

    [TestCase(1U, 0)]
    [TestCase(2U, 0)]
    [TestCase(3U, 1)]
    [TestCase(5U, 0)]
    [TestCase(7U, 2)]
    [TestCase(255U, 7)]
    [TestCase(0b00111011U, 3)]
    [TestCase(0b11001011U, 2)]
    [TestCase(0b0011101110111111U, 9)]
    [TestCase(0b11111011101111110011101110111111, 20)]
    [TestCase(0b11111111111111111111111111111111, 31)]
    public void CountOccurrenceOf11InBinaryNumberRepresentaionCorrect(uint number, int expected)
    {
        string binary = Convert.ToString(number, 2);
        string filled = string.Empty.PadLeft(32 - binary.Length, '0') + binary;
        Assert.That(expected == CountOccurrenceOf11InBinaryNumberRepresentaion(number), $"Incorrect number of ocurence 11 in binary number representation {filled}");
    }
}