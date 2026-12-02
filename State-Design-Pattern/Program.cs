

using State_Design_Pattern;

try
{
    Exam exam = new Exam();
    exam.Publish();
    exam.Start();
    exam.Closed();
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}