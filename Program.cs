namespace OperatorsAndControlFlow
{
    class Program
    {
        static void Main()
        {
            // Task1
            int points = 10;
            points +=5;
            Console.WriteLine("After adding 5 points:" +points);

            points *= 2;
            Console.WriteLine("Points after doubling: " + points);

            Console.WriteLine("Is the score greater than 20? " + (points > 20));

            Console.WriteLine("Post-increment: " + points++);
            Console.WriteLine("Pre-increment: " + ++points);
            
            //Task2
            int marks = 72;
            int attendance = 80;

            if (marks >= 80)
            {
                Console.WriteLine("Grade: A");
            }
            else if (marks >= 60)
            {
                Console.WriteLine("Grade: B");
            }
            else if (marks >= 40)
            {
                Console.WriteLine("Grade: C");
            }
            else
            {
                Console.WriteLine("Grade: Fail");
            }

            if (marks >= 40 && attendance >= 75)
            {
                Console.WriteLine("Pass Eligible");
            }
            else
            {
                Console.WriteLine("Not Eligible");
            }
            Console.WriteLine("Marks: " + marks);
            Console.WriteLine("Attendance: " + attendance);
            
            // Task 3
            int choice = 2;

            Console.WriteLine("Library Menu");
            Console.WriteLine("1. Borrow");
            Console.WriteLine("2. Return");
            Console.WriteLine("3. Renew");
            Console.Write("Enter your choice: ");

            switch (choice)
            {
                case 1:
                    Console.WriteLine("Selected Borrow");
                    break;

                case 2:
                    Console.WriteLine("Selected Return");
                    break;

                case 3:
                    Console.WriteLine("Selected Renew");
                    break;

                default:
                    Console.WriteLine("Invalid choice");
                    break;
            }

            string? memberName = null;

            Console.WriteLine("Member name: " + (memberName ?? "Guest"));

            memberName ??= "Guest";

            Console.WriteLine("Final member name: " + memberName);

            //Task4
            int[] dailyAttendance = { 20, 22, 21, 24, 23 };

            int total = 0;

            for (int i = 0; i < dailyAttendance.Length; i++)
            {
                Console.WriteLine("Day " + (i + 1) + ": " + dailyAttendance[i]);
                total += dailyAttendance[i];
            }

            Console.WriteLine("Total using for loop: " + total);

            int count = 0;
            while (count < dailyAttendance.Length)
            {
                Console.WriteLine("Attendance: " + dailyAttendance[count]);
                count++;
            }

            int j = 0;
            do
            {
                Console.WriteLine("Attendance: " + dailyAttendance[j]);
                j++;
            }
            while (j < dailyAttendance.Length);

            foreach (int day in dailyAttendance)
            {
                Console.WriteLine("Daily attendance: " + day);
            }

            //Task5
            for (int row = 1; row <= 3; row++)
            {
                for (int seat = 1; seat <= 4; seat++)
                {
                    Console.WriteLine("Row " + row + " - Seat " + seat);
                }
            }

            // Continue and Break
            for (int seat = 1; seat <= 4; seat++)
            {
                if (seat == 2)
                {
                    continue;
                }

                if (seat == 4)
                {
                    break;
                }

                Console.WriteLine("Available Seat: " + seat);
            }

            //Task6

            try
            {
                Console.Write("Enter first number: ");
                int num1 = int.Parse(Console.ReadLine()!);

                Console.Write("Enter second number: ");
                int num2 = int.Parse(Console.ReadLine()!);

                int result = num1 / num2;

                Console.WriteLine("Result: " + result);
            }
            catch (FormatException)
            {
                Console.WriteLine("Please enter valid numbers.");
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("Cannot divide by zero.");
            }
            finally
            {
                Console.WriteLine("Calculator finished.");
            }

        }
    }
}
