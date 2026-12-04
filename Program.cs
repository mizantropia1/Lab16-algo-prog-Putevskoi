Console.WriteLine("Шаг 1. Исходный код.");
Console.Write("Сколько студентов в группе? ");
int studentsCount = int.Parse(Console.ReadLine());
int[] grades = new int[studentsCount];

for (int i = 0; i < grades.Length; i++) {
    Console.Write($"Оценка студента {i + 1}: ");
    grades[i] = int.Parse(Console.ReadLine());
}

foreach (int grade in grades) {
    Console.WriteLine(grade);
}



Console.WriteLine();
Console.WriteLine("Шаг 1. Выполненное задание.");
Console.Write("Сколько студентов в группе? ");
int studentsCount1 = int.Parse(Console.ReadLine());
int[] grades1 = new int[studentsCount1];
int sum1 = 0;

for (int i = 0; i < grades1.Length; i++) {
    Console.Write($"Оценка студента {i + 1}: ");
    grades1[i] = int.Parse(Console.ReadLine());
    sum1 += grades1[i];
}

foreach (int grade1 in grades1) {
    Console.WriteLine(grade1);
}
double avar1 = (double)sum1 / grades1.Length;
Console.WriteLine($"Средний балл группы: {avar1}");



Console.WriteLine();
Console.WriteLine("Шаг 2. Исходный код.");
int[] points = { 4, 7, 2, 9, 5 };

for (int i = 0; i < points.Length; i++) {
    points[i] = points[i] + 1;
}

foreach (int point in points) {
    Console.WriteLine(point);
}



Console.WriteLine();
Console.WriteLine("Шаг 2. Выполненное задание.");
int[] points1 = {4, 7, 2, 9, 5, 11, 15};

for (int i = 0; i < points1.Length; i++) {
    if (points1[i] < 10) {
        points1[i] = points1[i] + 1;
    }
}

foreach (int point1 in points1) {
    Console.WriteLine(point1);
}