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
int[] points = {4, 7, 2, 9, 5};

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



Console.WriteLine();
Console.WriteLine("Шаг 3. Исходный код.");
int[] grades2 = {4, 5, 3, 5, 4, 2};

for (int i = 0; i < grades2.Length - 1; i++) {
    for (int j = 0; j < grades2.Length - 1 - i; j++) {
        if (grades2[j] > grades2[j + 1]) {
            int temp2 = grades2[j];
            grades2[j] = grades2[j + 1];
            grades2[j + 1] = temp2;
        }
    }
}

foreach (int grade2 in grades2)
{
    Console.WriteLine(grade2);
}



Console.WriteLine();
Console.WriteLine("Шаг 3. Выполненное задание.");
int[] grades3 = {4, 5, 3, 5, 4, 2};

for(int a = 0; a < grades3.Length; a++) {
    for(int b = 0; b < grades3.Length -1 - a; b++) {
        if (grades3[b] < grades3[b+1]) {
            int temp3 = grades3[b];
            grades3[b] = grades3[b + 1];
            grades3[b + 1] = temp3;
        }
    }
}
foreach (int grade3 in grades3) {
    Console.WriteLine(grade3);
}



Console.WriteLine();
Console.WriteLine("Шаг 4. Исходный код.");
int[] GenerateScheduleSlots(int lessonsCount) {
    int[] slots = new int[lessonsCount];

    for (int i = 0; i < lessonsCount; i++) {
        slots[i] = i + 1;
    }

    return slots;
}

int[] slots = GenerateScheduleSlots(6);

foreach (int slot in slots) {
    Console.WriteLine(slot);
}



Console.WriteLine();
Console.WriteLine("Шаг 4. Выполненное задание.");
int[] GenerateScheduleSlots1(int lessonsCount1) {
    int[] slots1 = new int[lessonsCount1];

    for (int c = 0; c < lessonsCount1; c++) {
        slots1[c] = c + 1;
    }

    return slots1;
}

int[] GenerateEvenSlots1(int lessonsCount1) {
    int[] evenSlots1 = new int[lessonsCount1];
    int evenNumber1 = 2; 

    for (int j = 0; j < lessonsCount1; j++) {
        evenSlots1[j] = evenNumber1;
        evenNumber1 += 2; 
    }
    return evenSlots1;
}

int[] slots1 = GenerateScheduleSlots1(6);

foreach (int slot1 in slots1) {
    Console.WriteLine(slot1);
}

int[] evenSlots1 = GenerateEvenSlots1(6);
Console.WriteLine("Чётные слоты (2, 4, 6...):");

foreach (int evenSlot1 in evenSlots1) {
    Console.WriteLine(evenSlot1);
}



Console.WriteLine();
Console.WriteLine("Шаг 5. Исходный код.");
int[] grades4 = {4, 5, 3, 5, 4, 2};
Array.Sort(grades4);

foreach (int grade4 in grades4) {
    Console.WriteLine(grade4);
}



Console.WriteLine();
Console.WriteLine("Задача А.");
Console.Write("Введите N: ");
int n = int.Parse(Console.ReadLine());

int[] squares = new int[n];

for (int i = 0; i < n; i++) {
    squares[i] = (i + 1) * (i + 1); 
}

foreach (int square in squares) {
    Console.WriteLine(square);
}



Console.WriteLine();
Console.WriteLine("Задача Б.");
int[] numbers = {3, -3, 0, -1, 8, -7, 4};

for (int i = 0; i < numbers.Length; i++) {
    if (numbers[i] < 0) {
        numbers[i] = 0;
    }
}

foreach (int number in numbers) {
    Console.Write(number + " ");
    Console.WriteLine();
}



Console.WriteLine();
Console.Write("Введите свою фамилию: "); 
string surname = Console.ReadLine()!.Trim(); 
if (string.IsNullOrEmpty(surname)) { 
Console.WriteLine("Фамилия не введена. Завершение работы."); 
return; 
} 
Random rnd = new(surname.GetHashCode() + DateTime.Now.DayOfYear); 
var assigned = Enumerable.Range(1, 10) 
.OrderBy(_ => rnd.Next()) 
.Take(2) 
.OrderBy(x => x) 
.ToList();
Console.WriteLine($"Задачи: №{assigned[0]} и №{assigned[1]}"); 



Console.WriteLine();
Console.WriteLine("Вариант 3. Сортировка строк.");
string[] names = {"Дарья", "Борис", "Анна", "Егор", "Виктор"};

for (int i = 0; i < names.Length - 1; i++) {
    for (int j = 0; j < names.Length - 1 - i; j++) {
        if (string.Compare(names[j], names[j + 1]) > 0) {
            string tempName = names[j];
            names[j] = names[j + 1];
            names[j + 1] = tempName;
        }
    }
}

foreach (string name in names) {
    Console.WriteLine(name);
}



Console.WriteLine();
Console.WriteLine("Вариант 5. Разворот массива.");
int[] values = {10, 20, 30, 40, 50};

for (int i = 0; i < values.Length / 2; i++) {
    int j = values.Length - 1 - i;

    int tempValue = values[i];
    values[i] = values[j];
    values[j] = tempValue;
}

foreach (int value in values) {
    Console.WriteLine(value);
}