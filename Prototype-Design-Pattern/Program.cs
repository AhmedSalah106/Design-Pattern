

using Prototype_Design_Pattern;

Exam mathExam = new Exam("Math", 60);

Exam newExam = mathExam.Clone();

Console.WriteLine(newExam);